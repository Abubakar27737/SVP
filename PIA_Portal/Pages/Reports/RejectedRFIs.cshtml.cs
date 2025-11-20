using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.Reports
{
    public class RejectedRFIsModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        protected readonly ILogger<RejectedRFIsModel> _logger;

        public RejectedRFIsModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            ILogger<RejectedRFIsModel> logger)
        {
            _rfiDetailsService = rfiDetailsService;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _logger = logger;
        }

        public void OnGet()
        {
        }

        [PermissionAuthorize("ViewRejectedRFIsReport")]
        public async Task<IActionResult> OnPostAllRejectedDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view rejected RFI report",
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
                                //specs = new BaseSpecification<RFIDetails>((u => u.TaskStatus == "REJECTED" && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution);
                                specs = new BaseSpecification<RFIDetails>((u => u.Shipments.Any(x => x.IsRejected && x.HasLeftWorkflow) && u.IsActive && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments);
                            else
                                //specs = new BaseSpecification<RFIDetails>((u => u.TaskStatus == "REJECTED" && u.IsActive && u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport), u => u.Terminal, u => u.Institution);
                                specs = new BaseSpecification<RFIDetails>((u => u.Shipments.Any(x => x.IsRejected && x.HasLeftWorkflow) && u.IsActive && u.InstitutionCode == user.InstitutionCode && u.IsInspectionReport), u => u.Terminal, u => u.Institution, u => u.Shipments);
                            var result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostAllRejectedDTResponseAsync @ Reports\RejectedRFIs RejectedRFIsModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostDTResponseAsync @ Reports\RejectedRFIs RejectedRFIsModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }
    }
}

