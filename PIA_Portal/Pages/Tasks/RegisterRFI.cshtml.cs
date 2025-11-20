using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.EmailService;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal
{
    [PermissionAuthorize("RegisterRFIDetails")]
    public class RegisterRFIModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IUserManagementService _userMgmtService;
        private readonly AWSEmailSender _emailSender;
        private IShipmentService _shipmentService;
        private IActualCargoQuantityService _acQuantityService;
        private IAuditTrailService _auditTrailService;
        private TRMSService _trmsService;
        protected readonly ILogger<RegisterRFIModel> _logger;

        public RegisterRFIModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, IShipmentService shipmentService,
            IAuditTrailService auditTrailService, ILogger<RegisterRFIModel> logger, AWSEmailSender emailSender, IActualCargoQuantityService acQuantityService
            , TRMSService trmsService)
        {
            _rfiDetailsService = rfiDetailsService;
            _emailSender = emailSender;
            _userMgmtService = userMgmtService;
            _shipmentService = shipmentService;
            _acQuantityService = acQuantityService;
            _auditTrailService = auditTrailService;
            _logger = logger;
            _trmsService = trmsService;
        }

        public TRMSSummaryPendingNXPFormsResponse TRMSSummaryNXPsResponse { get; set; }
        public string ErrorMessage { get; set; }
        public bool NXPListTabIsSelected { get; set; }
        public string ApplicationNumber { get; set; }


        public async Task OnGet(string applicationNumber /*nt pageNo = 0, bool nxpListTabIsSelected = false*/)
        {
            ApplicationNumber = applicationNumber;
            //NXPListTabIsSelected = nxpListTabIsSelected;
            //var response = await _trmsService.GetSummaryPendingNXPForms(SummaryNXPType.PENDING, page:pageNo);
            //TRMSSummaryNXPsResponse = response.Result;
            //ErrorMessage = response.ErrorMessage;
        }

        public async Task<IActionResult> OnPostRFIDetailsAsync()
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
                        RFIDetails rfiDetails = JsonConvert.DeserializeObject<RFIDetails>(requestBody);
                        RFIDetails rfiDetails_IR = JsonConvert.DeserializeObject<RFIDetails>(requestBody);
                        if (rfiDetails != null /*&& rfiDetails.InstitutionCode == user.InstitutionCode*/)
                        {
                            rfiDetails_IR.IsInspectionReport = true;
                            rfiDetails.ExporterEmailAddress = rfiDetails_IR.ExporterEmailAddress;
                            rfiDetails_IR.ImporterName = rfiDetails_IR.ConsigneeName;
                            rfiDetails_IR.ImporterAddress = rfiDetails_IR.ConsigneeAddress;
                            rfiDetails.ImporterName = rfiDetails.ConsigneeName;
                            rfiDetails.ImporterAddress = rfiDetails.ConsigneeAddress;
                            rfiDetails.InstitutionCode = user.InstitutionCode;
                            rfiDetails_IR.InstitutionCode = user.InstitutionCode;
                            rfiDetails.TaskStatus = WorkflowStatus.INCOMPLETE_RFI_REGISTRATION.ToString();
                            rfiDetails_IR.TaskStatus = WorkflowStatus.INCOMPLETE_RFI_REGISTRATION.ToString();
                            rfiDetails.HasCompletedRFIFormRegistration = false;
                            rfiDetails_IR.HasCompletedRFIFormRegistration = false;
                            rfiDetails.CreatedBy = user.Id; rfiDetails.IsActive = true;
                            rfiDetails_IR.CreatedBy = user.Id; rfiDetails_IR.IsActive = true;
                            rfiDetails.RegisteredByPIAUserId = rfiDetails_IR.RegisteredByPIAUserId = user.Id;
                            rfiDetails.Shipments.ToList().ForEach(x => { x.IsActive = true; x.HasCertificateBeenGenerated = false; x.CreatedDate = DateTime.Now; });
                            rfiDetails_IR.Shipments.ToList().ForEach(x => { x.IsActive = true; x.IsInspectionReport = true; x.HasCertificateBeenGenerated = false; x.CreatedDate = DateTime.Now; x.Id = default(int); x.Cargos.ToList().ForEach(a => { a.IsInspectionReport = true; a.Id = default(int); }); });
                            var result = await _rfiDetailsService.AddRFIDetailsAsync(rfiDetails);
                            rfiDetails_IR.RFINumber = result.RFINumber;
                            var result_IR = await _rfiDetailsService.AddRFIDetailsAsync(rfiDetails_IR);
                            if (result == null || rfiDetails_IR == null)
                            {
                                return new ConflictObjectResult("An RFI form with inputed NXP number already exist.");
                            }
                            else
                            {
                                List<Cargo> cargos = new List<Cargo>();
                                List<string> cargoNames = new List<string>();
                                var cargosListByShipment = result_IR.Shipments.Select(x => x.Cargos);
                                foreach(var item in cargosListByShipment)
                                {
                                    cargos.AddRange(item);
                                }
                                foreach (var item in cargos)
                                {
                                    if (cargoNames.Contains(item.Name))
                                    {
                                        var acq = await _acQuantityService.GetByRFIAndName(result_IR.Id, item.Name);
                                        acq.CargoQuantity += item.Quantity;
                                        await _acQuantityService.UpdateAsync(acq, user.Id);
                                    }
                                    else
                                    {
                                        await _acQuantityService.CreateAsync(new ActualCargoQuantity
                                        {
                                            RFIDetailsId = result_IR.Id,
                                            CargoName = item.Name,
                                            CargoQuantity = item.Quantity
                                        }, user.Id);
                                    }
                                    cargoNames.Add(item.Name);
                                }
                            }
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "Register RFI Page", ActivityDetail = $"Registered new RFI details with NXP: {result_IR.NxpNumber}",
                                UserId = user.Id
                            });
                            var code = _rfiDetailsService.GenerateUniqueRFIRegistrationToken(result_IR.RFINumber);
                            var callbackUrl = Url.Page(
                                "/Tasks/CompleteRegistration",
                                pageHandler: null,
                                values: new { code },
                                protocol: Request.Scheme);

                            var piaDocumentationTeamUsers = await _userMgmtService.GetUsersInRoleWithinInstitutionAsync("DOCUMENTATION TEAM", user.InstitutionCode);
                            var piaDocumentationTeamUsersEmails = piaDocumentationTeamUsers?.Select(x => x.Email)?.ToList();
                            var emailAddressList = new List<string>() { rfiDetails.ExporterEmailAddress };
                            if (piaDocumentationTeamUsersEmails != null && piaDocumentationTeamUsersEmails.Count > 0)
                            {
                                emailAddressList.AddRange(piaDocumentationTeamUsersEmails);
                            }
                                    await _emailSender.SendEmailAsync(
                                emailAddressList,
                                $"COMPLETE YOUR REGISTRATION ON RFI FORM - {rfiDetails.NxpNumber}",
                                $"Dear {rfiDetails.ExporterName}, <p> This is a request from your designated PIA to complete your RFI form, to enable them proceed with the inspection phase.</p> <p>Please click on the link below to get started.</p> <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>Complete Registration</a>.",
                                null);
                            return new JsonResult("Success");
                        }
                        //else
                        //{
                        //    if(rfiDetails.InstitutionCode == user.InstitutionCode)
                        //        return new ConflictObjectResult("This RFI form has a different PIA selected");
                        //}
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running GetOptions @ Task\RegisterRFI IndexModel : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\RegisterRFI RegisterRFIModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest("requestBody Length was not greater than 0");
        }
    }
}