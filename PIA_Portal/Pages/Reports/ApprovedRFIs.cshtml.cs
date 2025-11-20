using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.Reports
{
    public class ApprovedRFIsModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        protected readonly ILogger<ApprovedRFIsModel> _logger;

        public ApprovedRFIsModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            ILogger<ApprovedRFIsModel> logger)
        {
            _rfiDetailsService = rfiDetailsService;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _logger = logger;
        }

        public void OnGet()
        {
        }

        [PermissionAuthorize("ViewApprovedRFIsReport")]
        public async Task<IActionResult> OnPostAllPApprovedDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view approved RFI report",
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
                            BaseSpecification<RFIDetails> specs;
                            //var IT_Users = (await _userMgmtService.GetUsersInRoleAsync("DOCUMENTATION OFFICER")).Select(x => x.Id).ToList();
                            if (user.IsInternalUser)
                                //specs = new BaseSpecification<RFIDetails>((u => (IT_Users.Contains(u.AssignedPIAUserId) || u.TaskStatus == "APPROVED") && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution);
                                //specs = new BaseSpecification<RFIDetails>((u => u.Shipments.Any(x => x.HasLeftInspection && x.HasLeftWorkflow) && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments, u => u.AssignedPIAUser);
                                specs = new BaseSpecification<RFIDetails>((u => u.HasPCIBeenGenerated && !u.HasCCIBeenGenerated && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments, u => u.AssignedPIAUser);
                            else
                                //specs = new BaseSpecification<RFIDetails>((u => (IT_Users.Contains(u.AssignedPIAUserId) || u.TaskStatus == "APPROVED") && u.IsActive && u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport), u => u.Terminal, u => u.Institution);
                                //specs = new BaseSpecification<RFIDetails>((u => u.Shipments.Any(x => x.HasLeftInspection && x.HasLeftWorkflow) && u.IsActive && u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments, u => u.AssignedPIAUser);
                                specs = new BaseSpecification<RFIDetails>((u => u.HasPCIBeenGenerated && !u.HasCCIBeenGenerated && u.IsActive && u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments, u => u.AssignedPIAUser);
                            var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Reports\ApprovedRFIs ApprovedRFIsModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Reports\ApprovedRFIs ApprovedRFIsModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewApprovedRFIsReport")]
        public async Task<IActionResult> OnPostAllApprovedDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view approved RFI report",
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
                            BaseSpecification<RFIDetails> specs;
                            if (user.IsInternalUser)
                                //specs = new BaseSpecification<RFIDetails>((u => u.TaskStatus == "APPROVED" && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution);
                                specs = new BaseSpecification<RFIDetails>((u => u.Shipments.Any(x => x.IsApproved && x.HasLeftWorkflow) && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments, u => u.AssignedPIAUser);
                            //else if((await _userMgmtService.IsUserInOilPIAAsync(user)))
                            //    specs = new BaseSpecification<RFIDetails>((u => u.Shipments.Any(x => x.IsApproved && x.HasLeftWorkflow && !string.IsNullOrWhiteSpace(x.PCINumber)) && u.IsActive && u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments, u => u.AssignedPIAUser);
                            else
                                specs = new BaseSpecification<RFIDetails>((u => u.Shipments.Any(x => x.IsApproved && x.HasLeftWorkflow) && u.IsActive && u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments, u => u.AssignedPIAUser);
                            var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Reports\ApprovedRFIs ApprovedRFIsModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Reports\ApprovedRFIs ApprovedRFIsModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }
    }
}
