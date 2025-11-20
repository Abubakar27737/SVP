using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PIA_Model.Helper;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using PIA_Portal.Pages.ViewModels;

namespace PIA_Portal
{
    [PermissionAuthorize("ViewInspectionDetails")]
    public class RFIEditInspectionModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IShipmentService _shipmentService;
        private ICargoTypeService _cargoTypeService;
        private IUserManagementService _userMgmtService;
        private IRegulatorService _regService;
        private ITerminalService _portService;
        private IQualityGradeService _qGradeService;
        private IInstitutionService _instService;
        private IInspectionAttachmentService _iasService;
        private IRegulatorCertificateVerificationService _rcvService;
        private IAuditTrailService _auditTrailService;
        private IAuthorizationService _authorizationService;
        private IActualCargoQuantityService _acQuantityService;
        private TRMSService _trmsService;
        protected readonly ILogger<RFIEditInspectionModel> _logger;
        private readonly string _systemUserUsername;

        public RFIEditInspectionModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, IRegulatorService regService, IShipmentService shipmentService,
            IAuditTrailService auditTrailService, IInspectionAttachmentService iasService, ILogger<RFIEditInspectionModel> logger, IRegulatorCertificateVerificationService rcvService,
            ITerminalService portService, IQualityGradeService qGradeService, IInstitutionService instService, IAuthorizationService authorizationService, IConfiguration config, IActualCargoQuantityService acQuantityService,
            ICargoTypeService cargoTypeService, TRMSService trmsService)
        {
            _rfiDetailsService = rfiDetailsService;
            _cargoTypeService = cargoTypeService;
            _userMgmtService = userMgmtService;
            _regService = regService;
            _auditTrailService = auditTrailService;
            _iasService = iasService;
            _instService = instService;
            _rcvService = rcvService;
            _portService = portService;
            _qGradeService = qGradeService;
            _authorizationService = authorizationService;
            _acQuantityService = acQuantityService;
            _shipmentService = shipmentService;
            _systemUserUsername = config.GetValue<string>("SYSTEM_USERNAME");
            _logger = logger;
            _trmsService = trmsService;
        }

        public RFIDetails RFIDetails { get; set; }
        public PIA_Model.Models.Shipment Shipment { get; set; }
        //public List<ActualCargoQuantity> ActualCargoQuantities { get; set; }
        public List<RegulatorCertificateVerification> RegulatorCVs { get; set; }
        public bool CanEditInspectionDetails { get; set; }
        public bool StillHasShipmentsInWorkflow { get; set; }
        public bool IsOilBasedPIA { get; set; }
        public List<InspectionAttachment> InspectionAttachments { get; set; }
        public List<Container> Containers { get; set; }
        public List<IGrouping<DateTime?, PIA_Model.Models.Shipment>> GroupedShipments { get; set; }
        public string RFIDetails_ExportTerminal { get; set; } = "";


        public async Task<IActionResult> OnGetAsync(int? id, int? shipmentId)
        {
            if (id == null)
            {
                return NotFound();
            }
            var user = await _userMgmtService.GetUserAsync(User);
            IsOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
            if (user.IsInternalUser)
            {
                RFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(id.Value);
            }
            else 
            { 
                RFIDetails = await _rfiDetailsService.GetRFIDetailsWithInspectionShipmentsDetailsInLoggedInInstitutionAsync(id.Value, user.InstitutionCode);
            }
            if (RFIDetails == null)
            {
                return NotFound();
            }
            RFIDetails.Shipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport && x.IsActive).OrderByDescending(x => x.CreatedDate).ToList();
            if(RFIDetails.Shipments != null)
            {
                foreach (var shipmentItem in RFIDetails.Shipments)
                {
                    shipmentItem.Cargos = shipmentItem.Cargos.Where(x => x.IsActive)?.ToList();
                }
            }
            Shipment = (shipmentId == null) ? RFIDetails.Shipments.FirstOrDefault(x => !x.HasLeftWorkflow) : RFIDetails.Shipments.FirstOrDefault(x => x.Id == shipmentId.Value);
            //Shipment.Cargos = Shipment.Cargos.Where(x => x.IsActive).ToList();
            GroupedShipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport).GroupBy(x => x.ExpectedShippingDate).ToList();
            if (Shipment != null) 
            {
                Shipment.InspectionOfficerAppraisal = string.IsNullOrWhiteSpace(Shipment.InspectionOfficerAppraisal) ?
                    System.Net.WebUtility.HtmlDecode(RFIDetails.InspectionOfficerAppraisal)
                    : Shipment.InspectionOfficerAppraisal;
                Containers = await _rfiDetailsService.GetShipmentContainersAsync(Shipment.Id);
            }
            InspectionAttachments = (Shipment != null)? _iasService.GetAllAttachmentsForSpecifiedShipment(Shipment.Id).ToList() : new List<InspectionAttachment>();
            RegulatorCVs = (Shipment != null)? _rcvService.GetAllForShipment(Shipment.Id).ToList() : new List<RegulatorCertificateVerification>();
            var allRegulatorsForThisLoggedInUser = IsOilBasedPIA ? _regService.GetAll().Where(x => x.Type == "OIL").ToList()
                                                                : _regService.GetAll().Where(x => x.Type == "NON-OIL").ToList();
            foreach (var reg in allRegulatorsForThisLoggedInUser)
            {
                if (!RegulatorCVs.Select(x => x.RegulatorId).Contains(reg.Id))
                {
                    RegulatorCVs.Add(new RegulatorCertificateVerification() { 
                     RegulatorId = reg.Id,
                     Regulator = reg,
                     IsVerified = false
                    });
                }
            }
            StillHasShipmentsInWorkflow = _shipmentService.DoesNXPHaveAnyShipmentStillInWorkflow(id.Value);
            ViewData["Ports"] = new SelectList(_portService.GetAll(), "Id", "Name");
            ViewData["Ports"] = new SelectList(_portService.GetAll(), "Id", "Name");
            ViewData["Shipments"] = new SelectList(RFIDetails.Shipments, "Id", "CreatedDate");
            var allCountries = _shipmentService.FetchAllCountries();
            ViewData["Countries"] = allCountries == null ? null : new SelectList(allCountries, "Name", "Name");
            CanEditInspectionDetails = (RFIDetails.AssignedPIAUserId == user.Id && (await _authorizationService.AuthorizeAsync(User, "PermissionCanEditInspectionDetails")).Succeeded);
            //ActualCargoQuantities = await _acQuantityService.GetByRFIId(id.Value);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Edit Inspection Page",
                ActivityDetail = $"User attempted to view Inspection page of RFI with ID: {id}",
                UserId = user.Id
            });
            RFIDetails_ExportTerminal = !string.IsNullOrWhiteSpace(RFIDetails.ExportTerminal) && int.TryParse(RFIDetails.ExportTerminal, out int expTerminal) ?
                _portService.GetAll().FirstOrDefault(x => x.Id == expTerminal).Name : "";
            return Page();
        }

        public async Task<IActionResult> OnGetPorts()
        {
            var ports = _portService.GetAll().Select(x => new {Id = x.Id, Name = x.Name});
            return new JsonResult(ports);
        }

        public async Task<IActionResult> OnGetCargoMaxQuantity(int? id)
        {
            decimal? _maxQuantity = 0;
            var _rfiDetails = await _rfiDetailsService.GetRFIDetailsAsync(id.Value);
            foreach (var item in _rfiDetails.Shipments)
            {
                _maxQuantity += item.Cargos.Sum(x => x.Quantity.Value);
            }
            decimal? MaxQuantity = 0;
            var TRMSRFI = await _rfiDetailsService.GetRFIDetailsByNXPNumberAsync(_rfiDetails.NxpNumber, false);
            foreach (var item in TRMSRFI.Shipments)
            {
                MaxQuantity += item.Cargos.Sum(x => x.Quantity.Value);
            }
            MaxQuantity = MaxQuantity - _maxQuantity;
            return new JsonResult(MaxQuantity);
        }

        public async Task<IActionResult> OnGetMaxQuantityForAllCargos(int? id)
        {
            var acqs = await _acQuantityService.GetByRFIId(id.Value);
            return new JsonResult(acqs);
        }

        [PermissionAuthorize("DownloadAttachmentFile")]
        public async Task<IActionResult> OnGetDownloadAttachmentAsync(int? id)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            if (id == null)
                return Content("filename not present");
            var attachment = _iasService.GetAll().FirstOrDefault(x => x.Id == id);
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), attachment.FileLocation);

            var memory = new MemoryStream();
            using (var stream = new FileStream(fullPath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Edit Inspection Page",
                ActivityDetail = $"User attempted to download file with ID: {id}",
                UserId = user.Id
            });
            memory.Position = 0;
            return File(memory, ContentTypeGetter.GetContentType(attachment.Name), Path.GetFileName(fullPath));
        }

        public IActionResult OnGetCargoTypes()
        {
            return new JsonResult(_cargoTypeService.GetAll());
        }

        public async Task<IActionResult> OnGetGetRemainingQuantityAsync(int splitShipmentId, string nxpNumber)
        {
            try
            {
                var user = await _userMgmtService.GetUserAsync(User);
                (decimal totalQuantity, decimal usedQuantity) = await _trmsService.GetRemainingQuantityForSpecifiedCargoOnTrmsAsync(splitShipmentId, nxpNumber, user.InstitutionCode);
                decimal remainingQuantity = (totalQuantity * 1.1m) - usedQuantity;
                return new JsonResult(remainingQuantity);
            }
            catch (Exception ex)
            {
                return new JsonResult( ex.Message);
            }
        }

        public IActionResult OnGetQualityGrades(int cargoType)
        {
            return new JsonResult(_qGradeService.GetAllForSpecifiedCargoType(cargoType));
        }

        public async Task<IActionResult> OnGetCargosAsync(int? rfiId)
        {
            var _rfiDetails = await _rfiDetailsService.GetRFIDetailsAsync(rfiId.Value);
            _rfiDetails = await _rfiDetailsService.GetRFIDetailsByRFINumber(_rfiDetails.RFINumber, false);
            List<string> cargoNames = new List<string>();
            if (_rfiDetails.Shipments != null)
            {
                foreach (var item in _rfiDetails.Shipments)
                {
                    cargoNames.AddRange(item.Cargos.Select(x => x.Name));
                }
                cargoNames = cargoNames.Distinct().ToList();
            }
            return new JsonResult(cargoNames);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    RFIDetails rfiDetails = JsonConvert.DeserializeObject<RFIDetails>(requestBody);
                    if (rfiDetails != null)
                    {
                        try
                        {
                            await _rfiDetailsService.UpdateRFIDetailsAsync(rfiDetails);
                            return new OkResult();
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("EditRFIDetailsOnInspectionPage")]
        public async Task<IActionResult> OnPostInspectionDetailsAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    RFIDetails rfiDetails = JsonConvert.DeserializeObject<RFIDetails>(requestBody);
                    if (rfiDetails != null)
                    {
                        try
                        {
                            await _rfiDetailsService.UpdateOnlyModifiedRFIDetailsFieldsAsync(rfiDetails);
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "RFI Edit Inspection Page",
                                ActivityDetail = $"User attempted to Edit RFI-Details On InspectionPage for RFI with ID: {rfiDetails.Id}",
                                UserId = user.Id
                            });
                            return new JsonResult("Success");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest("requestBody Length was not greater than 0");
        }
        [PermissionAuthorize("EditRFIDetailsOnInspectionPage")]
        public async Task<IActionResult> OnPostACQDetailsAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    ACQViewModel acqDetails = JsonConvert.DeserializeObject<ACQViewModel>(requestBody);
                    if (acqDetails != null)
                    {
                        try
                        {
                            if(acqDetails.acqList != null)
                            {
                                foreach(var item in acqDetails.acqList) {
                                    var acq = await _acQuantityService.GetByRFIAndName(acqDetails.rfiId, item.name);
                                    acq.CargoQuantity = item.quantity;
                                    await _acQuantityService.UpdateAsync(acq, user.Id);
                                }
                            }
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "RFI Edit Inspection Page",
                                ActivityDetail = $"User attempted to Edit Actual Cargo Quantities On InspectionPage for RFI with ID: {acqDetails.rfiId}",
                                UserId = user.Id
                            });
                            return new JsonResult("Success");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest("requestBody Length was not greater than 0");
        }

        public async Task<IActionResult> OnPostDeleteContainerAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            //var systemUserId = (await _userMgmtService.GetUserByUsernameAsync(_systemUserUsername)).Id;
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    JObject requestDetails = JObject.Parse(requestBody);
                    int containerId = Convert.ToInt32(requestDetails["ContainerId"].ToString());
                    try
                    {
                        await _shipmentService.DeleteContainerAsync(containerId, user.Id);
                        await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                        {
                            AccessedModule = "RFI Edit Inspection Page",
                            ActivityDetail = $"User attempted to delete container details with ID: {containerId}",
                            UserId = user.Id
                        });
                        return new JsonResult(new { message = "Success" });
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running OnPostDeleteContainerAsync @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDeleteContainerAsync @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest("requestBody Length was not greater than 0");
        }

        public async Task<IActionResult> OnPostDeleteAttachmentAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var systemUserId = (await _userMgmtService.GetUserByUsernameAsync(_systemUserUsername)).Id;
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    JObject requestDetails = JObject.Parse(requestBody);
                    int attachmentId = Convert.ToInt32(requestDetails["AttachmentId"].ToString());
                    try
                    {
                        await _iasService.DeleteAttachmentAsync(attachmentId, systemUserId, user.Id);
                        var attachmentName = _iasService.GetAll().FirstOrDefault(x => x.Id == attachmentId).Name;
                        await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                        {
                            AccessedModule = "RFI Edit Inspection Page",
                            ActivityDetail = $"User attempted to remove attachment with ID: {attachmentId}",
                            UserId = user.Id
                        });
                        return new JsonResult(new { message = "Success" });
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Partial\RFIEditInspection RFIEditInspectionModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest("requestBody Length was not greater than 0");
        }
    
    }
}