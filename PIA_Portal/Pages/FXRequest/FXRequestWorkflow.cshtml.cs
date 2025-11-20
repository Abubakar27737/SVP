using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using PIA_Portal.Pages.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PIA_Portal.Pages.FXRequest
{
    public class FXRequestWorkflowModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IFxRequestService _fxRequestService;

        protected readonly ILogger<FXRequestWorkflowModel> _logger;
        private readonly IEmailSender _emailSender;

        private readonly long _fileSizeLimit;
        private readonly string[] _permittedExtensions = { ".pdf", ".png", ".jpg" };
        private readonly string _targetFilePath;

        public FXRequestWorkflowModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            IFxRequestService fxRequestService, ILogger<FXRequestWorkflowModel> logger, IEmailSender emailSender, IConfiguration config)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _fxRequestService = fxRequestService;
            _logger = logger;
            _emailSender = emailSender;
            _fileSizeLimit = config.GetValue<long>("FileSizeLimit");
            _targetFilePath = config.GetValue<string>("StoredFxFilesPath");
        }

        public List<FxWorkflowCommunication> FxWorkflowCommunications { get; set; }
        public FxRequest FxRequest { get; set; }
        [BindProperty] public FxMyTaskCloseViewModel FxMyTaskCloseViewModel { get; set; }
        public bool IsOwner { get; set; } = false;
        public bool HasParentRole { get; set; }
        public bool HasChildRole { get; set; }
        public PIAUser LoggedInUser { get; set; }


        public async Task<IActionResult> OnGet(int fxRequestId)
        {
            var user = LoggedInUser = await _userMgmtService.GetUserAsync(User);
            FxRequest = await _fxRequestService.GetAll(user).Include(x => x.FxAttachments).FirstOrDefaultAsync(x => x.Id == fxRequestId);
            FxMyTaskCloseViewModel = new FxMyTaskCloseViewModel { fxRequestId = fxRequestId };
            FxWorkflowCommunications = await _fxRequestService.GetAllFxWorkflowCommunications().Where(x => x.FxRequestId == fxRequestId).ToListAsync();

            HasParentRole = (await _userMgmtService.GetUserGroupParentNameAsync(user)) != null;
            HasChildRole = !string.IsNullOrWhiteSpace((await _userMgmtService.GetUserGroupChildNameAsync(user)));

            IsOwner = FxRequest.AssignedUserId == user.Id;
            if (User.IsInRole("FMD APPROVER") && FxRequest.Stage == nameof(WorkflowStages.FMD_APPROVER))
                IsOwner = true;

            return Page();
        }

        public async Task<IActionResult> OnGetEscalationUsersAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var roleName = (User.IsInRole("FMD APPROVER")) ? null : await _userMgmtService.GetUserGroupParentNameAsync(user);
            var escalationUsers = user.IsInternalUser ? await _userMgmtService.GetUsersInRoleAsync(roleName) : await _userMgmtService.GetUsersInRoleWithinInstitutionAsync(roleName, user.InstitutionCode);

            return new JsonResult(escalationUsers);
        }

        public async Task<IActionResult> OnGetDeEscalationUsersAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var roleName = User.IsInRole("TED REVIEWER") ? null : await _userMgmtService.GetUserGroupChildNameAsync(user);
            var escalationUsers = user.IsInternalUser ? await _userMgmtService.GetUsersInRoleAsync(roleName) : await _userMgmtService.GetUsersInRoleWithinInstitutionAsync(roleName, user.InstitutionCode);

            return new JsonResult(escalationUsers);
        }

        [PermissionAuthorize("FxEscalate&De-escalateTask")]
        public async Task<IActionResult> OnPostMoveTaskAsync()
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
                        MyFxTaskMoveViewModel mtmVM = JsonConvert.DeserializeObject<MyFxTaskMoveViewModel>(requestBody);
                        if (mtmVM != null)
                        {
                            await _fxRequestService.AssignFxRequestAsync(mtmVM.fxRequestId, user.Id, mtmVM.assignedUserId, mtmVM.subject, mtmVM.message);
                            //todo: if task has already been assigned and is no longer with logged in user, stop the system from sending out emails
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "Fx Request Workflow Page",
                                ActivityDetail = $"User with id {user.Id} attempted to transfer task from his/her workflow with Fx Request Id: {mtmVM.fxRequestId}, to user with id : {mtmVM.assignedUserId}",
                                UserId = user.Id
                            });
                            await _emailSender.SendEmailAsync(
                                user.Email,
                                "NEW SVP WORKFLOW TASK",
                                $"Dear {user.Name}, <p> A new Fx Request task has just been assigned to you. Kindly log into the Stakeholder Validation Portal and navigate to Tasks ==> My Tasks to access this task.</p>");
                            return new JsonResult("Success");
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running @ FXRequest\FXRequestWorkflow OnPostMoveTaskAsync : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running @ FXRequest\FXRequestWorkflow OnPostMoveTaskAsync : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ReturnFxRequestFormToFinancialInstitution")]
        public async Task<IActionResult> OnPostSendToFIForCorrectionAsync()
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
                        FxTEDToFIViewModel mtmVM = JsonConvert.DeserializeObject<FxTEDToFIViewModel>(requestBody);
                        if (mtmVM != null)
                        {
                            await _fxRequestService.SendToFIForCorrectionAsync(mtmVM.fxRequestId, user.Id, mtmVM.correctionMessage);
                            //todo: if task has already been assigned and is no longer with logged in user, stop the system from sending out emails
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "Fx Request Workflow Page",
                                ActivityDetail = $"User with id {user.Id} attempted to transfer task from his/her workflow with Fx Request Id: {mtmVM.fxRequestId}, to FI",
                                UserId = user.Id
                            });
                            var fxRequest = await _fxRequestService.GetAll(user).Include(x => x.Institution).FirstOrDefaultAsync(x => x.Id == mtmVM.fxRequestId);
                            await _emailSender.SendEmailAsync(
                                fxRequest.Institution.Email,
                                "NEW SVP WORKFLOW TASK",
                                $"Dear {user.Name}, <p> A new Fx Request task has just been returned to you. Kindly log into the Stakeholder Validation Portal and navigate to Tasks ==> Returned Tasks to access this task, make the necessary corrections and submit.</p><p>Thank you.</p>");
                            return new JsonResult("Success");
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running @ FXRequest\FXRequestWorkflow OnPostSendToFIForCorrectionAsync : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostMoveTaskAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("CloseFxTaskWorkflow")]
        public async Task<IActionResult> OnPostCloseTasksAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var file = HttpContext.Request.Form.Files.FirstOrDefault(x => x.Name?.ToLower() == "approval"); 
            
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "FX Request Workflow Page",
                ActivityDetail = $"User attempted to mark fx request as {FxMyTaskCloseViewModel.status} for FxRequest with id ==>{FxMyTaskCloseViewModel.fxRequestId}",
                UserId = user.Id
            });
            string error = string.Empty;
            if (file.Length > _fileSizeLimit) error = "This file is bigger than the file limit. ";
            await _fxRequestService.MarkFxRequestStatusAsync(FxMyTaskCloseViewModel.fxRequestId, user.Id, FxMyTaskCloseViewModel.status, file, 0, _targetFilePath, _permittedExtensions);

            return new JsonResult("Success");
        }
    }
}
