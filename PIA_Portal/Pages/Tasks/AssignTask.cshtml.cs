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
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using PIA_Portal.Pages.ViewModels;

namespace PIA_Portal
{
    [Authorize]
    public class AssignTaskModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        protected readonly ILogger<AssignTaskModel> _logger;
        private readonly string _systemUserUsername;

        public AssignTaskModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, ILogger<AssignTaskModel> logger,
            IAuditTrailService auditTrailService, IConfiguration config)
        {
            _rfiDetailsService = rfiDetailsService;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _systemUserUsername = config.GetValue<string>("SYSTEM_USERNAME");
            _logger = logger;
        }

        [BindProperty]
        public PIAUser AssignedUser { get; set; }
        public bool IsDocumentationManager { get; set; } = false;

        [PermissionAuthorize("ViewUnassignedTasks")]
        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var InspectionOfficers = await _userMgmtService.GetInspectionAgentsForSpecifiedInstitutionAsync(user.InstitutionCode, "INSPECTION OFFICER");
            var DocumentationOfficers = await _userMgmtService.GetInspectionAgentsForSpecifiedInstitutionAsync(user.InstitutionCode, "DOCUMENTATION OFFICER");
            IsDocumentationManager = await _userMgmtService.IsUserADOCUMENTATIONMANAGER(user);
            if (InspectionOfficers == null) 
            {
                ViewData["InspectionOfficers"] = null;
            }
            else
            {
                ViewData["InspectionOfficers"] = new SelectList(InspectionOfficers, "Id", "Name");
            }
            ViewData["DocumentationOfficers"] = (DocumentationOfficers == null) ? null : new SelectList(DocumentationOfficers, "Id", "Name");

            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = "User attempted to view all unassigned tasks",
                UserId = user.Id
            });
            return Page();
        }

        [PermissionAuthorize("ViewTasksForReassigning")]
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
                        var user = await _userMgmtService.GetUserAsync(User);
                        try
                        {
                            BaseSpecification<RFIDetails> specs;
                            DataTableResponse result;
                            if (user.IsInternalUser)
                            {
                                specs = new BaseSpecification<RFIDetails>(u => u.IsActive && u.AssignedPIAUserId != null && u.HasCompletedRFIFormRegistration && u.Shipments.Any(x => !x.HasLeftInspection) && u.IsInspectionReport, u => u.Institution, u => u.AssignedPIAUser);
                                result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            }
                            else
                            {
                                specs = new BaseSpecification<RFIDetails>(u => u.InstitutionCode == user.InstitutionCode && u.AssignedPIAUserId != null && u.HasCompletedRFIFormRegistration && u.Shipments.Any(x => !x.HasLeftInspection) && u.IsActive && u.IsInspectionReport, u => u.Institution, u => u.AssignedPIAUser);
                                result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            }
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "My Tasks Page",
                                ActivityDetail = "User attempted to view all tasks available for reassignment",
                                UserId = user.Id
                            });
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

        [PermissionAuthorize("ViewDocumentationTeamTasksForAssigning")]
        public async Task<IActionResult> OnPostDTDocumentationPoolResponseAsync()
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
                        var user = await _userMgmtService.GetUserAsync(User);
                        try
                        {
                            BaseSpecification<RFIDetails> specs;
                            DataTableResponse result;
                            if (user.IsInternalUser)
                            {
                                specs = new BaseSpecification<RFIDetails>(u => u.AssignedPIAUserId == null && u.IsInspectionReport &&
                                u.TaskStatus != "REJECTED" && u.TaskStatus != "APPROVED" && u.InDocumentationPool == true && u.HasCompletedRFIFormRegistration, u => u.Institution);
                                result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            }
                            else
                            {
                                specs = new BaseSpecification<RFIDetails>(u => u.InstitutionCode == user.InstitutionCode && u.AssignedPIAUserId == null && u.IsInspectionReport &&
                                u.TaskStatus != "REJECTED" && u.TaskStatus != "APPROVED" && u.InDocumentationPool == true && u.HasCompletedRFIFormRegistration, u => u.Institution);
                                result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            }
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "My Tasks Page",
                                ActivityDetail = "User attempted to view all tasks available for assignment",
                                UserId = user.Id
                            });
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

        [PermissionAuthorize("ViewTasksForAssigning")]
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
                        var user = await _userMgmtService.GetUserAsync(User);
                        try
                        {
                            BaseSpecification<RFIDetails> specs;
                            DataTableResponse result;
                            if (user.IsInternalUser)
                            {
                                specs = new BaseSpecification<RFIDetails>(u => u.AssignedPIAUserId == null && u.IsInspectionReport && u.HasCompletedRFIFormRegistration, u => u.Institution);
                                result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            }
                            else
                            {
                                specs = new BaseSpecification<RFIDetails>(u => u.InstitutionCode == user.InstitutionCode && u.AssignedPIAUserId == null && u.IsInspectionReport &&
                                u.TaskStatus != "REJECTED" && u.TaskStatus != "APPROVED" && u.HasCompletedRFIFormRegistration, u => u.Institution);
                                result = await _rfiDetailsService.GetOptionResponseWithCriteriaAndSpec(options, specs);
                            }
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "My Tasks Page",
                                ActivityDetail = "User attempted to view all tasks available for assignment",
                                UserId = user.Id
                            });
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

        [PermissionAuthorize("AssignTasks")]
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
                        AssignTaskViewModel atVM = JsonConvert.DeserializeObject<AssignTaskViewModel>(requestBody);
                        if (atVM != null)
                        {
                            await _rfiDetailsService.AssignMultipleRFIDetailsAsync(atVM.rfidIds, user.Id, atVM.assignedUserId, systemUserId);
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "Assign Tasks Page",
                                ActivityDetail = $"User attempted to assign tasks with ids: {string.Join(",", atVM.rfidIds)} to user with id: {atVM.assignedUserId}",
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