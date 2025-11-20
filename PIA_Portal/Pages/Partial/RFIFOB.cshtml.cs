using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using PIA_Portal.Pages.ViewModels;

namespace PIA_Portal.Pages.Partial
{
    public class RFIFOBModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IShipmentService _shipmentService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IAuthorizationService _authorizationService;
        private IInstitutionService _instService;
        protected readonly ILogger<RFIFOBModel> _logger;
        private IInspectionAttachmentService _iasService;

        public RFIFOBModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, IShipmentService shipmentService, IInstitutionService instService,
            IAuditTrailService auditTrailService, ILogger<RFIFOBModel> logger, IAuthorizationService authorizationService, IInspectionAttachmentService iasService)
        {
            _rfiDetailsService = rfiDetailsService;
            _shipmentService = shipmentService;
            _iasService = iasService;
            _userMgmtService = userMgmtService;
            _instService = instService;
            _auditTrailService = auditTrailService;
            _authorizationService = authorizationService;
            _logger = logger;
        }

        public RFIDetails RFIDetails { get; set; }
        [BindProperty] public int CargoID { get; set; }
        [BindProperty] public decimal CargoUnitPrice { get; set; }
        [BindProperty] public bool IsOilBasedPIA { get; set; }
        [BindProperty] public string InvoiceNumber { get; set; }
        [BindProperty] public DateTime InvoiceDate { get; set; }
        [BindProperty] public int ShipmentID { get; set; }
        public bool CanEditDocumentationRoleDetails { get; set; }
        public Shipment Shipment { get; set; }
        public List<InspectionAttachment> InspectionAttachments { get; set; }
        //public List<IGrouping<object, PIA_Model.Models.Shipment>> GroupedShipments { get; set; }
        //public List<object> GroupedShipments { get; set; }

        //public class GroupedShipmentsVM
        //{
        //    public DateTime? ExpectedShippingDate { get; set; }
        //    public string VesselName { get; set; }
        //    public string DestinationPort { get; set; }
        //}

        public async Task<IActionResult> OnGetAsync(int? id, int? shipmentId)
        {
            if (id == null)
            {
                return Page();
            }
            var user = await _userMgmtService.GetUserAsync(User);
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
            if (RFIDetails.Shipments != null)
            {
                foreach (var shipmentItem in RFIDetails.Shipments)
                {
                    shipmentItem.Cargos = shipmentItem.Cargos.Where(x => x.IsActive)?.ToList();
                }
            }
            Shipment = (shipmentId == null) ? RFIDetails.Shipments.FirstOrDefault(x => x.IsActive && x.IsInspectionReport && !x.HasLeftWorkflow)
                : RFIDetails.Shipments.FirstOrDefault(x => x.Id == shipmentId.Value);
            RFIDetails.Shipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport && x.IsActive && x.HasLeftWorkflow).Append(Shipment).ToList();
            //GroupedShipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport).GroupBy(x => x.ExpectedShippingDate).ToList();
            //var groupedShipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport).GroupBy(x => new { x.ExpectedShippingDate, x.VesselName, x.DestinationPort }).ToList();
            //GroupedShipments = new List<IGrouping<object, PIA_Model.Models.Shipment>>();
            //groupedShipments.ForEach(x => GroupedShipments.Add(x));
            RFIDetails.DocumentationOfficerAppraisal = System.Net.WebUtility.HtmlDecode(RFIDetails.DocumentationOfficerAppraisal);
            CanEditDocumentationRoleDetails = (RFIDetails.AssignedPIAUserId == user.Id && (await _authorizationService.AuthorizeAsync(User, "PermissionCanEditDocumentationRoleDetails")).Succeeded);
            InspectionAttachments = (Shipment != null) ? _iasService.GetAllAttachmentsForSpecifiedShipment(Shipment.Id).ToList() : new List<InspectionAttachment>();

            var institution = await _instService.FindInstitutionByIdAsync(RFIDetails.InstitutionCode);
            IsOilBasedPIA = institution.InstitutionType.Name == "Oil-Based PIA";
            //try
            //{
            //    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            //    {
            //        AccessedModule = "RFI Edit Inspection Page",
            //        ActivityDetail = $"User attempted to view Inspection page of RFI with ID: {id}",
            //        UserId = user.Id
            //    });
            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}
            return Page();
        }

        [PermissionAuthorize("CanEditDocumentationRoleDetails")]
        public async Task<IActionResult> OnPostSaveInvoiceDetailsAsync()
        {
            try
            {
                var result = await _shipmentService.SaveInvoiceDetailsForShipment(ShipmentID, InvoiceNumber, InvoiceDate);
                return new JsonResult(new { result });
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(ex);
            }
        }

        [PermissionAuthorize("CanEditDocumentationRoleDetails")]
        public async Task<IActionResult> OnPostSaveCargoAsync()
        {
            try
            {
                var user = await _userMgmtService.GetUserAsync(User);
                var institution = await _instService.FindInstitutionByIdAsync(user.InstitutionCode);
                IsOilBasedPIA = institution.InstitutionType.Name == "Oil-Based PIA";
                var result = await _shipmentService.EditCargoUnitPrice(CargoID, CargoUnitPrice, IsOilBasedPIA);
                return new JsonResult(new { fob = result.fob, nessLevy = result.nessLevy });
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(ex);
            }
        }

        [PermissionAuthorize("CanEditDocumentationRoleDetails")]
        public async Task<IActionResult> OnPostSaveFOBAsync()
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
                    MyTaskSaveCommentViewModel mtscVM = JsonConvert.DeserializeObject<MyTaskSaveCommentViewModel>(requestBody);                    
                    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                    {
                        AccessedModule = "My Tasks Page",
                        ActivityDetail = $"User attempted to save appraisal text for RFI form with no: {mtscVM.rfiDetailsId}",
                        UserId = user.Id
                    });
                    if (mtscVM != null)
                    {
                        try
                        {
                            var modifiedRFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(mtscVM.rfiDetailsId.Value);
                            if (modifiedRFIDetails.InstitutionCode != user.InstitutionCode)
                                throw new UnauthorizedAccessException();
                            modifiedRFIDetails.TotalFOBExporter = mtscVM.fob; modifiedRFIDetails.ModifiedBy = user.Id; modifiedRFIDetails.ModifiedDate = DateTime.Now;
                            await _rfiDetailsService.UpdateRFIDetailsAsync(modifiedRFIDetails);
                            return new JsonResult("Success");                            
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostMoveTaskAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostMoveTaskAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("CanEditDocumentationRoleDetails")]
        public async Task<IActionResult> OnPostSaveDocumentationAppraisalAsync()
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
                    MyTaskSaveCommentViewModel mtscVM = JsonConvert.DeserializeObject<MyTaskSaveCommentViewModel>(requestBody);
                    mtscVM.htmlText = System.Net.WebUtility.HtmlEncode(mtscVM.htmlText);
                    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                    {
                        AccessedModule = "My Tasks Page",
                        ActivityDetail = $"User attempted to save appraisal text for RFI form with no: {mtscVM.rfiDetailsId}",
                        UserId = user.Id
                    });
                    if (mtscVM != null)
                    {
                        try
                        {
                            //var modifiedRFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(mtscVM.rfiDetailsId);
                            //modifiedRFIDetails.InspectionOfficerAppraisal = mtscVM.htmlText; modifiedRFIDetails.ModifiedBy = user.Id; modifiedRFIDetails.ModifiedDate = DateTime.Now;
                            //await _rfiDetailsService.UpdateRFIDetailsAsync(modifiedRFIDetails);
                            var shipment = _shipmentService.GetAll().FirstOrDefault(x => x.Id == mtscVM.shipmentId.Value);
                            shipment.DocumentationAppraisal = mtscVM.htmlText; shipment.ModifiedBy = user.Id; shipment.ModifiedDate= DateTime.Now;
                            await _shipmentService.SimpleShipmentUpdateAsync(shipment);
                            return new JsonResult("Success");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostMoveTaskAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostMoveTaskAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }
    }
}
