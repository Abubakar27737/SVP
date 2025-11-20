using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services.PermissionsHelper;
using System.IO;
using System.Threading.Tasks;
using System;
using PIA_Model.Services;
using Microsoft.Extensions.Logging;

namespace PIA_Portal.Pages.FXRequest
{
    public class MyFxRequestsModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IFxRequestService _fxRequestService;

        protected readonly ILogger<MyFxRequestsModel> _logger;

        public MyFxRequestsModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            IFxRequestService fxRequestService, ILogger<MyFxRequestsModel> logger)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _fxRequestService = fxRequestService;
            _logger = logger;
        }

        public PIAUser LoggedInUser { get; set; }


        public async Task OnGet()
        {
            LoggedInUser = await _userMgmtService.GetUserAsync(User);
        }

        /// <summary>
        /// Fetches all pending FX Requests
        /// </summary>
        /// <returns></returns>        
        public async Task<IActionResult> OnPostAllDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "All FxRequests List Page",
                ActivityDetail = "User attempted to access all tasks",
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
                            BaseSpecification<FxRequest> specs = user.IsInternalUser ? new BaseSpecification<FxRequest>(u => u.IsActive, u => u.Institution)
                                : new BaseSpecification<FxRequest>((u => u.InstitutionCode == user.InstitutionCode && u.IsActive), u => u.Institution);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostAllDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostAllDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        /// <summary>
        /// Fetches all pending FX Requests awaiting correction by FI
        /// </summary>
        /// <returns></returns>        
        public async Task<IActionResult> OnPostFICDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My FxRequests List Page",
                ActivityDetail = "User attempted to access pending tasks awaiting FI corrections",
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
                            BaseSpecification<FxRequest> specs = user.IsInternalUser ? new BaseSpecification<FxRequest>((u => u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.PENDING) && u.Stage == nameof(WorkflowStages.FI_CORRECTION)), u => u.Institution)
                                : new BaseSpecification<FxRequest>((u => u.InstitutionCode == user.InstitutionCode && u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.PENDING) && u.Stage == nameof(WorkflowStages.FI_CORRECTION)), u => u.Institution);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostFICDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostFICDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        /// <summary>
        /// Fetches all my FX Requests 
        /// </summary>
        /// <returns></returns>
        [PermissionAuthorize("ViewMyFxAssignedTasks")]
        public async Task<IActionResult> OnPostMyDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My FxRequests List Page",
                ActivityDetail = "User attempted to access pending tasks",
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
                            BaseSpecification<FxRequest> specs = User.IsInRole("FMD APROVER") ? new BaseSpecification<FxRequest>((u => u.IsActive && u.Stage == nameof(WorkflowStages.FMD_APPROVER)), u => u.Institution, u => u.AssignedUser)
                                : new BaseSpecification<FxRequest>((u => u.IsActive && u.AssignedUserId == user.Id), u => u.Institution);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostPendingDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostPendingDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        /// <summary>
        /// Fetches all pending FX Requests awaiting final approval from CBN
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostPendingDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My FxRequests List Page",
                ActivityDetail = "User attempted to access pending tasks",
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
                            BaseSpecification<FxRequest> specs = user.IsInternalUser ? new BaseSpecification<FxRequest>((u => u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.PENDING)), u => u.Institution, u => u.AssignedUser)
                                : new BaseSpecification<FxRequest>((u => u.InstitutionCode == user.InstitutionCode && u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.PENDING)), u => u.Institution);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostPendingDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostPendingDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        /// <summary>
        /// Fetches all CBN Rejected FX Requests
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostRejectedDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My FxRequests List Page",
                ActivityDetail = "User attempted to access rejected tasks",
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
                            BaseSpecification<FxRequest> specs = user.IsInternalUser ? new BaseSpecification<FxRequest>((u => u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.REJECTED)), u => u.Institution, u => u.AssignedUser)
                                : new BaseSpecification<FxRequest>((u => u.InstitutionCode == user.InstitutionCode && u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.REJECTED)), u => u.Institution);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostRejectedDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostRejectedDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        /// <summary>
        /// Fetches all CBN Approved FX Requests
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostApprovedDTResponseAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My FxRequests List Page",
                ActivityDetail = "User attempted to access approved tasks",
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
                            BaseSpecification<FxRequest> specs = user.IsInternalUser ? new BaseSpecification<FxRequest>((u => u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.APPROVED)), u => u.Institution, u => u.AssignedUser)
                                : new BaseSpecification<FxRequest>((u => u.InstitutionCode == user.InstitutionCode && u.IsActive && u.ApprovalStatus == nameof(WorkflowStatus.APPROVED)), u => u.Institution);
                            DataTableResponse result = await _fxRequestService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            return new JsonResult(result);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostApprovedDTResponseAsync method : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running GetOptions @ FXRequest\MyFxRequests OnPostApprovedDTResponseAsync method : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }
    }
}
