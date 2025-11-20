using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services.PermissionsHelper;
using PIA_Model.Services;
using PIA_Portal.Pages.ViewModels;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PIA_Model.Helper.TRMS;

namespace PIA_Portal.Pages.FXRequest
{
    public class AssignFxRequestTaskModel : PageModel
    {
        private IFxRequestService _fxRequestService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        protected readonly ILogger<AssignFxRequestTaskModel> _logger;
        private readonly string _systemUserUsername;

        public AssignFxRequestTaskModel(IFxRequestService fxRequestService, IUserManagementService userMgmtService,
            ILogger<AssignFxRequestTaskModel> logger, IAuditTrailService auditTrailService, IConfiguration config)
        {
            _fxRequestService = fxRequestService;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _systemUserUsername = config.GetValue<string>("SYSTEM_USERNAME");
            _logger = logger;
        }

        [BindProperty]
        public PIAUser AssignedUser { get; set; }

        [PermissionAuthorize("ViewFxUnassignedTasks")]
        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var allTEDReviewers = await _userMgmtService.GetInspectionAgentsForSpecifiedInstitutionAsync(user.InstitutionCode, "TED REVIEWER");
            var allInternalUsers = await _userMgmtService.GetAllUsers().Where(x => x.IsInternalUser).ToListAsync();
            if (allTEDReviewers == null)
            {
                ViewData["AllTEDReviewers"] = null;
            }
            else
            {
                ViewData["AllTEDReviewers"] = new SelectList(allTEDReviewers, "Id", "Name");
            }
            ViewData["AllInternalUsers"] = new SelectList(allInternalUsers, "Id", "Name");

            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view all unassigned tasks",
                UserId = user.Id
            });
            return Page();
        }

        [PermissionAuthorize("ViewFxTasksForReassigning")]
        public async Task<IActionResult> OnPostAllDTResponseAsync()
        {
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
                            BaseSpecification<FxRequest> specs = new BaseSpecification<FxRequest>((u => u.IsActive && u.Stage != nameof(WorkflowStages.CLOSED)), u => u.Institution, u => u.AssignedUser);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\AssignFxRequestTask OnPostAllDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\AssignFxRequestTask OnPostAllDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ViewFxTasksForAssigning")]
        public async Task<IActionResult> OnPostDTResponseAsync()
        {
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
                            BaseSpecification<FxRequest> specs = new BaseSpecification<FxRequest>((u => u.IsActive && u.Stage == nameof(WorkflowStages.TED_APPROVER)), u => u.Institution, u => u.AssignedUser);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\AssignFxRequestTask OnPostDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\AssignFxRequestTask OnPostDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("AssignFxTasks")]
        public async Task<IActionResult> OnPostAssignTasksAsync()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            var systemUserId = (await _userMgmtService.GetUserByUsernameAsync(_systemUserUsername)).Id;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    try
                    {
                        var user = await _userMgmtService.GetUserAsync(User);
                        AssignFxTaskViewModel atVM = JsonConvert.DeserializeObject<AssignFxTaskViewModel>(requestBody);
                        if (atVM != null)
                        {
                            await _fxRequestService.AssignMultipleFxRequestsAsync(atVM.fxRequestIds, user.Id, atVM.assignedUserId);
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "Assign Tasks Page",
                                ActivityDetail = $"User attempted to assign tasks with ids: {string.Join(",", atVM.fxRequestIds)} to user with id: {atVM.assignedUserId}",
                                UserId = user.Id
                            });
                            return new JsonResult("Success");
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running GetOptions @ Task\AssignTask AssignTaskModel : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ Task\AssignTask AssignTaskModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest("requestBody Length was not greater than 0");
        }
    }
}