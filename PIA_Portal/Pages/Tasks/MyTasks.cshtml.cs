using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using PIA_Portal.Pages.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;
using PIA_Model.Services.PermissionsHelper;
using System.Text.Encodings.Web;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using PIA_Model.Services.EmailService;

namespace PIA_Portal
{
    [Authorize]
    public class MyTasksModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private ICargoTypeService _cargoTypeService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IContainerService _containerService;
        private ITerminalService _terminalService;
        private IShipmentService _shipmentService;
        private IInspectionAttachmentService _iasService;
        private IRegulatorCertificateVerificationService _rcvService;
        private IWorkflowCommunicationService _wfCommService;
        private IInstitutionService _instService;
        private IQualityGradeService _qGradeService;
        private TRMSService _trmsService;
        protected readonly ILogger<MyTasksModel> _logger;
        private readonly string _systemUserUsername;
        private readonly AWSEmailSender _emailSender;
        private readonly long _fileSizeLimit;
        private readonly string[] _permittedExtensions = { ".pdf", ".xlsx", ".png", ".jpg", ".docx" };
        private readonly string _targetFilePath;

        public MyTasksModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, ITerminalService terminalService, IShipmentService shipmentService, IAuditTrailService auditTrailService,
            IInspectionAttachmentService iasService, IRegulatorCertificateVerificationService rcvService, IConfiguration config, IWorkflowCommunicationService wfCommService, ILogger<MyTasksModel> logger,
            AWSEmailSender emailSender, IInstitutionService instService, IQualityGradeService qGradeService, IContainerService containerService, ICargoTypeService cargoTypeService, TRMSService trmsService)
        {
            _rfiDetailsService = rfiDetailsService;
            _cargoTypeService = cargoTypeService;
            _userMgmtService = userMgmtService;
            _emailSender = emailSender;
            _auditTrailService = auditTrailService;
            _terminalService = terminalService;
            _shipmentService = shipmentService;
            _iasService = iasService;
            _rcvService = rcvService;
            _containerService = containerService;
            _qGradeService = qGradeService;
            _wfCommService = wfCommService;
            _instService = instService;
            _logger = logger;
            _fileSizeLimit = config.GetValue<long>("FileSizeLimit");
            _targetFilePath = config.GetValue<string>("StoredFilesPath");
            _systemUserUsername = config.GetValue<string>("SYSTEM_USERNAME");
            _trmsService = trmsService;
        }

        public string All { get; set; }
        [BindProperty]public IFormFile FileCofQ { get; set; }
        [BindProperty]public int CofQ { get; set; }
        [BindProperty]public int RfiId4CofQ { get; set; }
        [BindProperty]public int ShipmentID { get; set; }
        public string QualityGrades { get; set; }
        public string AllCargoTypes { get; set; }
        public string AllExportTerminals { get; set; }
        public string AllCountries { get; set; }
        public string AllDischargeTerminals { get; set; }
        public bool IsOilBasedPIA { get; set; }

        public async Task<IActionResult> OnGetAsync(string all = null)
        {
            All = (all == null) ? "" : all;
            var ports = _terminalService.GetAll();
            ViewData["Ports"] = ports == null ? null : new SelectList(ports, "Name", "Name");
            var homeTerminals = _terminalService.FetchHomeTerminals(); //Assuming the country ID for Nigeria is 1
            ViewData["HomePorts"] = ports == null ? null : new SelectList(homeTerminals, "Name", "Name");
            var containerTypes = _containerService.GetAllContainerType();
            ViewData["ContainerTypes"] = containerTypes == null ? null : new SelectList(containerTypes, "ID", "Name");
            var allCountries = _shipmentService.FetchAllCountries();
            ViewData["Countries"] = allCountries == null? null : new SelectList(allCountries, "ID", "Name");
            var user = await _userMgmtService.GetUserAsync(User);
            IsOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
            QualityGrades = JsonConvert.SerializeObject(_qGradeService.GetAll().Select(x => x.Quality).ToList());
            AllCargoTypes = JsonConvert.SerializeObject(_cargoTypeService.GetAllForType(user.InstitutionCode).ToList());
            AllExportTerminals = JsonConvert.SerializeObject(_terminalService.FetchHomeTerminals().ToList());
            AllCountries = JsonConvert.SerializeObject(_shipmentService.FetchAllCountries().ToList());
            AllDischargeTerminals = JsonConvert.SerializeObject(_terminalService.GetAll().ToList());
            return Page();
        }

        public async Task OnGetUpdateTRMSNXPStatusAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _trmsService.CheckAndUpdateTRMSDetailsStatusForAllItemsAsync(user.InstitutionCode);
        }

        public async Task<IActionResult> OnGetItemsAsync(int? rfiId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var rfiDetails = rfiId.HasValue? await _rfiDetailsService.GetRFIDetailsAsync(rfiId.Value) : null;
            var rfiDetailsNIR = await _rfiDetailsService.GetRFIDetailsByNXPNumberAsync(rfiDetails?.NxpNumber, false);
            var shipment = rfiDetails?.Shipments.Where(x => x.IsInspectionReport && x.IsActive && !x.HasLeftWorkflow).FirstOrDefault();
            QualityGrades = JsonConvert.SerializeObject(_qGradeService.GetAll().Select(x => x.Quality).ToList());
            AllCargoTypes = shipment == null ? JsonConvert.SerializeObject(_cargoTypeService.GetAllForType(user.InstitutionCode).ToList())
                : JsonConvert.SerializeObject(rfiDetailsNIR.Shipments.OrderBy(x => x.CreatedDate).FirstOrDefault().Cargos.ToList());
            /*JsonConvert.SerializeObject(shipment.Cargos.ToList())*/
            //AllCargoTypes = JsonConvert.SerializeObject(_cargoTypeService.GetAllForType(user.InstitutionCode).ToList());
            AllExportTerminals = JsonConvert.SerializeObject(_terminalService.FetchHomeTerminals().ToList());
            AllCountries = JsonConvert.SerializeObject(_shipmentService.FetchAllCountries().ToList());
            AllDischargeTerminals = JsonConvert.SerializeObject(_terminalService.GetAll().ToList());
            return new JsonResult(new {
                QualityGrades = QualityGrades,
                AllCargoTypes = AllCargoTypes,
                AllExportTerminals = AllExportTerminals,
                AllCountries = AllCountries,
                AllDischargeTerminals = AllDischargeTerminals
            });
        }

        public async Task<JsonResult> OnGetTerminalsInSelectedCountryAsync(string countryID)
        {
            if (string.IsNullOrWhiteSpace(countryID)) return null;
            var terminals = await _terminalService.FetchCorrespondingTerminals(Convert.ToInt32(countryID)).ToListAsync();
            return new JsonResult(terminals);
        }

        [PermissionAuthorize("ResendLinkForUnregisteredTasks")]
        public async Task<IActionResult> OnGetResendRegistrationLink(int? rfiID, string type = "")
        {
            var user = await _userMgmtService.GetUserAsync(User);
            _ = rfiID ?? throw new ArgumentNullException(nameof(rfiID));
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to resend RFI (with id {rfiID.Value}) registration link to applicant",
                UserId = user.Id
            });
            _ = rfiID ?? throw new ArgumentNullException(nameof(rfiID));
            var rfiDets = await _rfiDetailsService.GetRFIDetailsAsync(rfiID.Value);
            //if (user.InstitutionCode != rfiDets.InstitutionCode)
            //    return new JsonResult("Action Failed, you are not registered as this applicant PIA");
            var rfiDetails = await _rfiDetailsService.GetRFIDetailsByRFINumber(rfiDets.RFINumber, false);
            var rfiDetails_IR = await _rfiDetailsService.GetRFIDetailsByRFINumber(rfiDets.RFINumber, true);
            rfiDetails.HasCompletedRFIFormRegistration = rfiDetails_IR.HasCompletedRFIFormRegistration = false;
            await _rfiDetailsService.UpdateRFIDetailsAsync(rfiDetails);
            await _rfiDetailsService.UpdateRFIDetailsAsync(rfiDetails_IR);
            var code = _rfiDetailsService.GenerateUniqueRFIRegistrationToken(rfiDets.RFINumber);
            var callbackUrl = Url.Page(
                "/Tasks/CompleteRegistration",
                pageHandler: null,
                values: new { code },
                protocol: Request.Scheme);

            var piaDocumentationTeamUsers = await _userMgmtService.GetUsersInRoleWithinInstitutionAsync("DOCUMENTATION TEAM", user.InstitutionCode);
            var piaDocumentationTeamUsersEmails = piaDocumentationTeamUsers?.Select(x => x.Email)?.ToList();
            var emailAddressList = new List<string>() { rfiDetails_IR.ExporterEmailAddress };
            if (piaDocumentationTeamUsersEmails != null && piaDocumentationTeamUsersEmails.Count > 0)
            {
                emailAddressList.AddRange(piaDocumentationTeamUsersEmails);
            }

            await _emailSender.SendEmailAsync(
                emailAddressList,
                "COMPLETE YOUR REGISTRATION ON RFI FORM",
                $"Dear {rfiDetails_IR.ExporterName}, <p> This is a request from your designated PIA to complete your RFI form, to enable them proceed with the inpection phase.</p> <p>Please click on the link below to get started.</p> <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>Complete Registration</a>."
                , null);
            var link = HtmlEncoder.Default.Encode(callbackUrl);
            if (type == "nakedLink")
                return new JsonResult("Success: " + callbackUrl);
            else
                return new JsonResult("Success: Link has been resent to applicants email address");
        }

        [PermissionAuthorize("UploadAttachments")]
        public async Task<IActionResult> OnPostFileUploadAsync(int? chunk, string name, IFormFile file, int rfiDetailsId, int shipmentId)
        {
            string trustedFileNameForFileStorage = (file == null)? "" : System.Net.WebUtility.HtmlEncode(file.FileName);
            if (CofQ == 1) 
            {
                file = FileCofQ;
                rfiDetailsId = RfiId4CofQ;
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                name = $"PIA CofQ{ext}";
                trustedFileNameForFileStorage = System.Net.WebUtility.HtmlEncode(name);
            }
            if (CofQ == 2) 
            {
                file = FileCofQ;
                rfiDetailsId = RfiId4CofQ;
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                name = $"DPR CofQ{ext}";
                trustedFileNameForFileStorage = System.Net.WebUtility.HtmlEncode(name);
            }
            var errors = "";
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if(file.Length == 0) errors += "This is an empty file. ";
            if(file.Length > _fileSizeLimit) errors += "This file is bigger than the file limit. ";
            var filePath = Path.Combine(_targetFilePath, (await _rfiDetailsService.GetFolderNameAsync(rfiDetailsId)) , trustedFileNameForFileStorage);
            chunk = chunk ?? 0;
            //name = name ?? trustedFileNameForFileStorage;
            name = trustedFileNameForFileStorage;
            var user = await _userMgmtService.GetUserAsync(User);
            var systemUserId = (await _userMgmtService.GetUserByUsernameAsync(_systemUserUsername)).Id;
            errors += await _iasService.AddFileAttachmentAsync(new InspectionAttachment()
            {
                Name = name,
                rfiDetailsId = rfiDetailsId,
                ShipmentId = shipmentId == 0? ShipmentID : shipmentId,
                FileLocation = filePath
            }, file, chunk, systemUserId, user.Id, _permittedExtensions);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to upload attachment with filename: {name} for RFI form with id: {rfiDetailsId}",
                UserId = user.Id
            });
            if (!string.IsNullOrWhiteSpace(errors)) return new BadRequestObjectResult(errors);
            return Content("chunk uploaded", "text/plain");
        }

        [PermissionAuthorize("ViewMyImmediateTasks")]
        public async Task<IActionResult> OnPostDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to access his/her immediate pending tasks",
                UserId = user.Id
            });
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
                    if (options != null)
                    {
                        try
                        {
                            BaseSpecification<RFIDetails> specs = new BaseSpecification<RFIDetails>((u => u.InstitutionCode == user.InstitutionCode
                            && u.AssignedPIAUserId == user.Id && u.IsInspectionReport && u.IsActive && u.TaskStatus != nameof(WorkflowStatus.APPROVED)
                            && u.TaskStatus != nameof(WorkflowStatus.REJECTED) && u.HasCompletedRFIFormRegistration) , u => u.Institution, u => u.AssignedPIAUser);
                            DataTableResponse result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\AssignTask AssignTaskModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\AssignTask AssignTaskModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewUnregisteredTasks")]
        public async Task<IActionResult> OnPostUnregisteredDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view all incompleted RFI registration tasks",
                UserId = user.Id
            });
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
                    if (options != null)
                    {
                        try
                        {
                            BaseSpecification<RFIDetails> specs = new BaseSpecification<RFIDetails>((u => u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport && u.IsActive && !u.HasCompletedRFIFormRegistration), u => u.Institution);
                            DataTableResponse result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\UnregisteredDTResponse MyTaskModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\UnregisteredDTResponse MyTaskModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewUnregisteredTasks")]
        public async Task<IActionResult> OnPostNakedRFILinkAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view all incompleted RFI registration tasks",
                UserId = user.Id
            });
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
                    if (options != null)
                    {
                        try
                        {
                            BaseSpecification<RFIDetails> specs = new BaseSpecification<RFIDetails>((u => u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport && u.IsActive && !u.HasCompletedRFIFormRegistration), u => u.Institution);
                            DataTableResponse result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\UnregisteredDTResponse MyTaskModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\UnregisteredDTResponse MyTaskModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewAllTasksAcrossAllOrganisations")]
        public async Task<IActionResult> OnPostAllDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view all pending tasks across all organisations",
                UserId = user.Id
            });
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
                    if (options != null)
                    {
                        try
                        {
                            BaseSpecification<RFIDetails> specs = new BaseSpecification<RFIDetails>((u => u.AssignedPIAUserId != null && u.IsActive && u.IsInspectionReport && u.HasCompletedRFIFormRegistration),u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser);
                            var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewAllTasksAcrossUsersInOwnOrganisation")]
        public async Task<IActionResult> OnPostAllPerInstitutionDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view all tasks for all users in own organisation",
                UserId = user.Id
            });
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
                    if (options != null)
                    {
                        try
                        {
                            BaseSpecification<RFIDetails> specs = user.IsInternalUser? new BaseSpecification<RFIDetails>((u => u.IsActive && u.IsInspectionReport && u.HasCompletedRFIFormRegistration),u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser)
                                : new BaseSpecification<RFIDetails>((u => u.InstitutionCode == user.InstitutionCode && u.IsActive && u.IsInspectionReport && u.HasCompletedRFIFormRegistration),u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser);
                            var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewAllTasksWorkedOnByUser")]
        public async Task<IActionResult> OnPostAllMyDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view all tasks he/she has worked on",
                UserId = user.Id
            });
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
                    if (options != null)
                    {
                        try
                        {
                            BaseSpecification<RFIDetails> specs = new BaseSpecification<RFIDetails>((u => u.InstitutionCode == user.InstitutionCode && _wfCommService.GetAllDistinctRFI_IDsFromAllCommunicationsMadeByUser(user.Id).Contains(u.Id) && u.IsActive && u.IsInspectionReport),u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser);
                            var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewAllReturned")]
        public async Task<IActionResult> OnPostAllReturnedDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Returned Tasks Page",
                ActivityDetail = "User attempted to view all returned tasks",
                UserId = user.Id
            });
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
                    if (options != null)
                    {
                        try
                        {
                            BaseSpecification<RFIDetails> specs = user.IsInternalUser? 
                                new BaseSpecification<RFIDetails>((u => new List<string> { nameof(WorkflowStatus.EXPORTER), nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT) }.Contains(u.TaskStatus) && u.IsActive && u.IsInspectionReport),u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser)
                                : new BaseSpecification<RFIDetails>((u => u.InstitutionCode == user.InstitutionCode && new List<string> { nameof(WorkflowStatus.EXPORTER), nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT) }.Contains(u.TaskStatus) && u.IsActive && u.IsInspectionReport),u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser);
                            
                            var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }


        //[PermissionAuthorize("ViewAllReturned")]
        //public async Task<IActionResult> OnPostAllawaitingNessLeyConfirmationDTResponseAsync()
        //{
        //    var user = await _userMgmtService.GetUserAsync(User);
        //    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
        //    {
        //        AccessedModule = "Returned Tasks Page",
        //        ActivityDetail = "User attempted to view all returned tasks",
        //        UserId = user.Id
        //    });
        //    MemoryStream stream = new MemoryStream();
        //    Request.Body.CopyTo(stream);
        //    stream.Position = 0;
        //    using (StreamReader reader = new StreamReader(stream))
        //    {
        //        string requestBody = reader.ReadToEnd();
        //        if (requestBody.Length > 0)
        //        {
        //            DataTableOptions options = JsonConvert.DeserializeObject<DataTableOptions>(requestBody);
        //            if (options != null)
        //            {
        //                try
        //                {
        //                    BaseSpecification<RFIDetails> specs = user.IsInternalUser ?
        //                        new BaseSpecification<RFIDetails>((u => u.TaskStatus == nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT) && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser)
        //                        : new BaseSpecification<RFIDetails>((u => u.InstitutionCode == user.InstitutionCode && u.TaskStatus == nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT) && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.AssignedPIAUser);

        //                    var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
        //                    return new JsonResult(result);
        //                }
        //                catch (Exception e)
        //                {
        //                    _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
        //                    return BadRequest(e.Message);
        //                }
        //            }
        //        }
        //    }
        //    _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
        //    return BadRequest();
        //}

        [PermissionAuthorize("SaveAppraisalText")]
        public async Task<IActionResult> OnPostSaveAppraisalAsync()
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
                            //var modifiedRFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(mtscVM.rfiDetailsId.Value);
                            //modifiedRFIDetails.InspectionOfficerAppraisal = mtscVM.htmlText; modifiedRFIDetails.ModifiedBy = user.Id; modifiedRFIDetails.ModifiedDate = DateTime.Now;
                            //await _rfiDetailsService.UpdateRFIDetailsAsync(modifiedRFIDetails);
                            var shipment = _shipmentService.GetAll().FirstOrDefault(x => x.Id == mtscVM.shipmentId.Value);
                            shipment.DocumentationAppraisal = mtscVM.htmlText; shipment.ModifiedBy = user.Id; shipment.ModifiedDate = DateTime.Now;
                            await _shipmentService.SimpleShipmentUpdateAsync(shipment);
                            return new JsonResult("Success");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostSaveAppraisalAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostSaveAppraisalAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("CreateOrUpdateCertificationsForRFIForm")]
        public async Task<IActionResult> OnPostCreateOrUpdateRegulatorCertificateVerificationAsync()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    var user = await _userMgmtService.GetUserAsync(User);
                    List<RegulatorCertificateVerification> rcvs = JsonConvert.DeserializeObject<List<RegulatorCertificateVerification>>(requestBody);
                    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                    {
                        AccessedModule = "My Tasks Page",
                        ActivityDetail = $"User attempted to update certification for RFI form with no: {rcvs[0].RFIDetailsId}",
                        UserId = user.Id
                    });
                    if (rcvs != null && rcvs?.Count > 0)
                    {
                        try
                        {
                            var result = await _rcvService.AddMultipleRegulatorCertificateVerificationAsync(rcvs, user.Id);
                            return new JsonResult("Success");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostCreateOrUpdateRegulatorCertificateVerificationAsync @ Task\MyTasks MyTasksModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostCreateOrUpdateRegulatorCertificateVerificationAsync @ Task\MyTasks MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("CreateNewShipment")]
        public async Task<IActionResult> OnPostAddShipmentAsync()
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
                    try {
                        PIA_Model.Models.Shipment shipment = JsonConvert.DeserializeObject<Shipment>(requestBody);
                        if (shipment != null)
                        {
                            if(shipment.Containers != null && shipment.Containers.Any())
                            {
                                shipment.Containers = shipment.Containers.Where(x => !string.IsNullOrWhiteSpace(x.Number) && x.ContainerTypeID != default)?.ToList();
                            }
                            shipment.IsInspectionReport = true; shipment.Cargos.ToList().ForEach(x => x.IsInspectionReport = true);
                            var newShipment = await _shipmentService.UpdateShipmentAsync(shipment, user.Id);
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "My Tasks Page",
                                ActivityDetail = $"User attempted to create new shipment with id: {newShipment.Id} for RFI form with no: {shipment.RFIDetailsId}",
                                UserId = user.Id
                            });
                            return new JsonResult("Success");
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running GetOptions @ Task\MyTask MyTasksModel : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\MyTask MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest("requestBody Length was not greater than 0");
        }

        [PermissionAuthorize("DeleteShipment")]
        public async Task<IActionResult> OnPostDeleteShipmentAsync()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    try
                    {
                        var user = await _userMgmtService.GetUserAsync(User);
                        int? shipmentId = JsonConvert.DeserializeObject<int?>(requestBody);
                        if (shipmentId != null)
                        {
                            await _shipmentService.DeleteShipmentAsync(shipmentId.Value);
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "My Tasks Page",
                                ActivityDetail = $"User attempted to delete new shipment with id: {shipmentId}",
                                UserId = user.Id
                            });
                            return new JsonResult("Success");
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running GetOptions @ Task\MyTask MyTasksModel : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\MyTask MyTasksModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }
    }
}