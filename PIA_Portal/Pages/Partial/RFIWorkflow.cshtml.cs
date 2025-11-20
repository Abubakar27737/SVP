using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using PIA_Portal.Pages.ViewModels;

namespace PIA_Portal
{
    [PermissionAuthorize("ViewWorkflow")]
    public class RFIWorkflowModel : PageModel
    {
        private IWorkflowCommunicationService _wfcService;
        private IRFIDetailsService _rfiDetailsService;
        private readonly IEmailSender _emailSender;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IInstitutionService _instService;
        protected readonly ILogger<RFIWorkflowModel> _logger;
        private TRMSService _trmsService;

        public RFIWorkflowModel(IWorkflowCommunicationService wfcService, IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService,
            IAuditTrailService auditTrailService, ILogger<RFIWorkflowModel> logger, IInstitutionService instService, IEmailSender emailSender, TRMSService trmsService)
        {
            _wfcService = wfcService;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _rfiDetailsService = rfiDetailsService;
            _instService = instService;
            _logger = logger;
            _emailSender = emailSender;
            _trmsService = trmsService;
        }

        public List<WorkflowCommunication> WorkflowCommunications { get; set; }
        public RFIDetails RFIDetails { get; set; }
        public int ShipmentId { get; set; }
        public string AssignedUserWorkflowRole { get; set; }
        public bool IsOilBasedPIA { get; set; }
        public bool IsOwner { get; set; }
        public bool HasParentRole { get; set; }
        public bool HasChildRole { get; set; }
        public bool IsInspectionAgent { get; set; }
        public bool CanRequestForInvoiceFromExporter { get; set; } = false;
        public bool IsDocumentationManager { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Workflow Page",
                ActivityDetail = $"User attempted to get task workflow with RFI ID: {id}",
                UserId = user.Id
            });
            if (id == null)
            {
                return Page();
            }
            HasParentRole = (await _userMgmtService.GetUserGroupParentNameAsync(user)) != null;
            HasChildRole = !String.IsNullOrWhiteSpace((await _userMgmtService.GetUserGroupChildNameAsync(user)));
            WorkflowCommunications = await _wfcService.GetAllWorkflowCommunicationLinkedWithSpecifiedRFIDetailsIdAsync(id.Value);
            RFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(id.Value);
            ShipmentId = RFIDetails.Shipments.FirstOrDefault(x => x.IsActive && x.IsInspectionReport && !x.HasLeftWorkflow).Id;
            ViewData["DocumentationTeamUsers"] = new SelectList(await _userMgmtService.GetUsersInRoleWithinInstitutionAsync("DOCUMENTATION OFFICER", user.InstitutionCode), "Id", "Name");
            var fetchRejectionReasonsResult = await _trmsService.RefreshAndSaveRejectionReasons(user.InstitutionCode, fetchFromOrigin: false);
            ViewData["RejectionReasons"] = new SelectList(fetchRejectionReasonsResult.Result, "Code", "Name");
            if (RFIDetails.AssignedPIAUserId != null)
            {
                var assignedUser = await _userMgmtService.GetUserByIdAsync(RFIDetails.AssignedPIAUserId);
                AssignedUserWorkflowRole = await _userMgmtService.GetUserWorkflowRoleNameAsync(assignedUser);
                IsOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
            }
            IsOwner = RFIDetails.AssignedPIAUserId == user.Id && RFIDetails.TaskStatus != WorkflowStatus.INCOMPLETE_RFI_REGISTRATION.ToString();
            IsInspectionAgent = User.IsInRole("INSPECTION OFFICER");
            IsDocumentationManager = User.IsInRole("DOCUMENTATION MANAGER");
            if (WorkflowCommunications == null)
            {
                return NotFound();
            }

            if (RFIDetails.AssignedPIAUserId == null && RFIDetails.IsInspectionReport && RFIDetails.TaskStatus != "REJECTED" && RFIDetails.TaskStatus != "APPROVED" && RFIDetails.InDocumentationPool == true && RFIDetails.HasCompletedRFIFormRegistration)
            { CanRequestForInvoiceFromExporter = true; }
            return Page();
        }

        public async Task<IActionResult> OnGetEscalationUsersAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var roleName = (User.IsInRole("INSPECTION MANAGER"))? null : await _userMgmtService.GetUserGroupParentNameAsync(user);
            var escalationUsers = user.IsInternalUser? await _userMgmtService.GetUsersInRoleAsync(roleName) : await _userMgmtService.GetUsersInRoleWithinInstitutionAsync(roleName, user.InstitutionCode);

            return new JsonResult(escalationUsers);
        }

        public async Task<IActionResult> OnGetDeEscalationUsersAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var roleName = (/*User.IsInRole("DOCUMENTATION OFFICER") || */User.IsInRole("INSPECTION OFFICER")) ? null : await _userMgmtService.GetUserGroupChildNameAsync(user);
            var escalationUsers = user.IsInternalUser ? await _userMgmtService.GetUsersInRoleAsync(roleName) : await _userMgmtService.GetUsersInRoleWithinInstitutionAsync(roleName, user.InstitutionCode);

            return new JsonResult(escalationUsers);
        }

        public async Task<IActionResult> OnGetDeEscalationUsersForDMAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var roleName = (/*User.IsInRole("DOCUMENTATION OFFICER") || */User.IsInRole("INSPECTION OFFICER")) ? null : await _userMgmtService.GetUserGroupChildNameAsync(user);
            var escalationDOUsers = await _userMgmtService.GetUsersInRoleWithinInstitutionAsync(roleName, user.InstitutionCode);
            var escalationIMUsers = await _userMgmtService.GetUsersInRoleWithinInstitutionAsync("INSPECTION MANAGER", user.InstitutionCode);

            return new JsonResult(new { docO = escalationDOUsers, insM = escalationIMUsers });
        }

        [PermissionAuthorize("Escalate&De-escalateTask")]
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
                    try {
                        var user = await _userMgmtService.GetUserAsync(User);
                        MyTaskMoveViewModel mtmVM = JsonConvert.DeserializeObject<MyTaskMoveViewModel>(requestBody);
                        if (mtmVM != null)
                        {
                            var nxp = _rfiDetailsService.GetAll().AsNoTracking().FirstOrDefault(x => x.Id == mtmVM.rfidId).NxpNumber;
                            if (User.IsInRole("DOCUMENTATION MANAGER") && (await _trmsService.CheckForPIA_REVIEWERStatusOnTrmsAsync(user.InstitutionCode, nxp)) != true) 
                            {
                                return new JsonResult("This NXP is no longer on your workflow on TRMS!");
                            }
                            //if (mtmVM.movementType == "INSPECTION2DOCUMENTATION")
                            //{
                            //    var isOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
                            //    var piaType = isOilBasedPIA ? PIAType.OIL : PIAType.NON_OIL;
                            //    var result = await _trmsService.ReturnNXPFormToExporter(mtmVM.rfidId, "001", "Kindly attach invoice, in order to proceed.", user.InstitutionCode, piaType);
                                
                            //    if (string.IsNullOrWhiteSpace(result.ErrorMessage) || (await _trmsService.CheckForPIA_REVIEWERStatusOnTrmsAsync(user.InstitutionCode, nxp)) != true)
                            //    { 
                            //        await _rfiDetailsService.AssignRFIDetailsAsync(mtmVM.rfidId, user.Id, mtmVM.assignedUserId, mtmVM.subject, mtmVM.message, mtmVM.movementType);
                            //    }
                            //    else
                            //    {
                            //        throw new Exception(result.ErrorMessage);
                            //    }
                            //}
                            //else
                            //{
                            //    await _rfiDetailsService.AssignRFIDetailsAsync(mtmVM.rfidId, user.Id, mtmVM.assignedUserId, mtmVM.subject, mtmVM.message, mtmVM.movementType);
                            //}
                            await _rfiDetailsService.AssignRFIDetailsAsync(mtmVM.rfidId, user.Id, mtmVM.assignedUserId, mtmVM.subject, mtmVM.message, mtmVM.movementType);

                            //todo: if task has already been assigned and is no longer with logged in user, stop the system from sending out emails
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "RFI Workflow Page",
                                ActivityDetail = $"User with id {user.Id} attempted to transfer task from his/her workflow with RFI ID: {mtmVM.rfidId}, to user with id : {mtmVM.assignedUserId}",
                                UserId = user.Id
                            });
                            await _emailSender.SendEmailAsync(
                                user.Email,
                                "NEW SVP WORKFLOW TASK",
                                $"Dear {user.Name}, <p> A new RFI task has just been assigned to you. Kindly log into the Stakeholder Validation Portal and navigate to Tasks ==> My Tasks to access this task.</p> <p>You can also click on the link below to get started.</p> <a href='{Url.Page("/Tasks/MyTasks", values: new { details = mtmVM.rfidId })}'>View Assigned Tasks</a>.");
                            return new JsonResult("Task Forwarded Successfully");
                        }
                    } 
                    catch (Exception e)
                    {
                        _logger.LogError(@"Error Occurred While Running OnPostMoveTaskAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + e.Message);
                        return BadRequest(e.Message);
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostMoveTaskAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("RejectTaskWorkflow")]
        public async Task<IActionResult> OnPostRejectTasksAsync()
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
                    var isOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
                    MyTaskCloseViewModel mtcVM = JsonConvert.DeserializeObject<MyTaskCloseViewModel>(requestBody);
                    if (mtcVM != null)
                    {
                        try
                        {
                            var updatedRFID = await _rfiDetailsService.GetRFIDetailsAsync(mtcVM.rfidId);
                            updatedRFID.TaskStatus = updatedRFID.HasSplitShipmentsFinished ? mtcVM.status : "PENDING"; updatedRFID.TaskEndRemark = mtcVM.remarks; updatedRFID.AssignedPIAUserId = null;
                            
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "RFI Workflow Page",
                                ActivityDetail = $"User attempted to close task workflow with RFI ID: {mtcVM.rfidId}",
                                UserId = user.Id
                            });
                            return new JsonResult("Success");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostRejectTasksAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostRejectTasksAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("ReturnNXPFormToExporter")]
        public async Task<IActionResult> OnPostReturnNXPFormToExporterAsync()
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
                    var isOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
                    ReturnToExporterViewModel viewModel = JsonConvert.DeserializeObject<ReturnToExporterViewModel>(requestBody);
                    if (viewModel != null)
                    {
                        try
                        {
                            var piaType = isOilBasedPIA ? PIAType.OIL : PIAType.NON_OIL;
                            var rfiObj = await _rfiDetailsService.GetRFIDetailsAsync(viewModel.rfidId);
                            rfiObj.RejectionReasonCode = viewModel.rejectionReasonCode;
                            rfiObj.ModifiedDate = DateTime.Now;
                            rfiObj.ModifiedBy = user.Id;
                            await _rfiDetailsService.UpdateRFIDetailsAsync(rfiObj);

                            //var result = isOilBasedPIA ? await _trmsService.ApproveOrRejectOilSplit(viewModel.shipmentId, false, null, user.InstitutionCode, null, viewModel.noteToExporter)
                            //    : await _trmsService.ApproveOrRejectNonOilSplit(viewModel.shipmentId, false, user.InstitutionCode, viewModel.noteToExporter);
                            var result = await _trmsService.ReturnNXPFormToExporter(viewModel.rfidId, viewModel.rejectionReasonCode, viewModel.noteToExporter, user.InstitutionCode, piaType);
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "RFI Workflow Page",
                                ActivityDetail = $"User attempted to NXPform to exporter with RFI ID: {viewModel.rfidId}",
                                UserId = user.Id
                            });
                            if (string.IsNullOrWhiteSpace(result.ErrorMessage))
                            {
                                return new JsonResult("Success");
                            }
                            else
                            { return BadRequest(result.ErrorMessage); }
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostReturnNXPFormToExporterAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostReturnNXPFormToExporterAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("CloseTaskWorkflow")]
        public async Task<IActionResult> OnPostCloseTasksAsync()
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
                    var isOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
                    MyTaskCloseViewModel mtcVM = JsonConvert.DeserializeObject<MyTaskCloseViewModel>(requestBody);
                    if (mtcVM != null)
                    {
                        try
                        {
                            var updatedRFID = await _rfiDetailsService.GetRFIDetailsAsync(mtcVM.rfidId);
                            if(updatedRFID.AssignedPIAUserId != user.Id) return new JsonResult("You are not the owner of this task!");
                            if((await _trmsService.CheckForPIA_REVIEWERStatusOnTrmsAsync(user.InstitutionCode, updatedRFID.NxpNumber)) != true)
                            {
                                return new JsonResult("This nxp is not at the PIA_REVIEWER stage on the TRMS workflow");
                            }
                            //updatedRFID.TaskStatus = updatedRFID.HasSplitShipmentsFinished? mtcVM.status : "PENDING";
                            updatedRFID.TaskStatus = "PENDING";
                            updatedRFID.TaskEndRemark = mtcVM.remarks;
                            //updatedRFID.AssignedPIAUserId = null; 
                            if (!isOilBasedPIA)//Check and confirm that an api is being called for oil
                            {
                                updatedRFID.RejectionReasonCode = mtcVM.rejectionReasonCode;
                                await _trmsService.ApproveOrRejectNonOilSplit(updatedRFID, mtcVM.status == "APPROVED", user.InstitutionCode, null);
                            }
                            else
                            {
                                await _rfiDetailsService.UpdateRFIDetailsAsync(updatedRFID);
                            }
                            //await _rfiDetailsService.CloseRFIShipment(updatedRFID, true, user.InstitutionCode, !isOilBasedPIA);
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "RFI Workflow Page",
                                ActivityDetail = $"User attempted to close task workflow with RFI ID: {mtcVM.rfidId}",
                                UserId = user.Id
                            });
                            return new JsonResult("Successful");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostCloseTasksAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostCloseTasksAsync @ Partial\RFIWorkflow RFIWorkflowModel : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }

        [PermissionAuthorize("CloseTaskWorkflow")]
        public async Task<IActionResult> OnPostUpdateTRMSStatusAsync()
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
                    UpdateTRMSStatusViewModel vm = JsonConvert.DeserializeObject<UpdateTRMSStatusViewModel>(requestBody);
                    if (vm != null)
                    {
                        try
                        {
                            var rfi = await _rfiDetailsService.GetRFIDetailsAsync(vm.rfidId);

                            await _trmsService.UpdateTRMSStatusAsync(rfi.InstitutionCode, rfi);
                            
                            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                            {
                                AccessedModule = "RFI Workflow Page",
                                ActivityDetail = $"User attempted to Update TRMS Status of task with RFI ID: {vm.rfidId}",
                                UserId = user.Id
                            });
                            return new JsonResult("Successful");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(@"Error Occurred While Running OnPostCloseTasksAsync @ Partial\RFIWorkflow OnPostUpdateTRMSStatusAsync : \n" + e.Message);
                            return BadRequest(e.Message);
                        }
                    }
                }
            }
            _logger.LogError(@"Error Occurred While Running OnPostCloseTasksAsync @ Partial\RFIWorkflow OnPostUpdateTRMSStatusAsync : \n" + "requestBody Length was not greater than 0");
            return BadRequest();
        }
    }
}