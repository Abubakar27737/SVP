using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Portal.Pages.ViewModels;
using System.IO;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Crypto;
using System.Linq;
using System.Collections.Generic;

namespace PIA_Portal.Pages.FXRequest
{
    public class TEDRequestReviewModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IFxRequestService _fxRequestService;

        protected readonly ILogger<TEDRequestReviewModel> _logger;

        public TEDRequestReviewModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            IFxRequestService fxRequestService, ILogger<TEDRequestReviewModel> logger)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _fxRequestService = fxRequestService;
            _logger = logger;
        }

        [BindProperty] public FxRequest FxRequest { get; set; }
        public bool IsOwner { get; set; }
        [BindProperty] public string Reviewer2ApproverMessage { get; set; }
        [BindProperty] public string TED_APPROVER { get; set; }
        public List<FxAttachmentType> AllAttachmentTypes { get; set; }
        public List<PIAUser> TED_Approvers { get; set; }


        public async Task<IActionResult> OnGet(int fxRequestId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            FxRequest = await _fxRequestService.GetAll(user).Include(x => x.FxAttachments).FirstOrDefaultAsync(x => x.Id == fxRequestId);
            IsOwner = FxRequest.AssignedUserId == user.Id && User.IsInRole("TED REVIEWER");
            TED_Approvers = await _userMgmtService.GetUsersInRoleAsync("TED APPROVER");
            return Page();
        }


        public async Task<IActionResult> OnPostApproveFxRequestFormAsync(int fxRequestId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            AllAttachmentTypes = _fxRequestService.GetAllFxAttachmentTypes().Where(x => !x.IsInternal).ToList();
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to save appraisal for form with fxRequestId: {fxRequestId}",
                UserId = user.Id
            });
            try
            {
                var data = HttpContext.Request.Form;
                foreach (var item in AllAttachmentTypes)
                {
                    string attchid = item.Id + "_id";
                    string attchrejected = item.Id + "_rejected";
                    string attchreason = item.Id + "_reason";
                    attchid = attchid.Replace(' ', '_');
                    attchrejected = attchrejected.Replace(' ', '_');
                    attchreason = attchreason.Replace(' ', '_');

                    var attachmentId = data.FirstOrDefault(x => x.Key == attchid).Value;
                    var attachmentRejectedStatus = data.FirstOrDefault(x => x.Key == attchrejected).Value;
                    var attachmentRejectedReason = data.FirstOrDefault(x => x.Key == attchreason).Value;
                    await _fxRequestService.AppraiseAttachmentAndAddCommunicationAsync(new FxAttachment
                    {
                        Id = Convert.ToInt32(attachmentId),
                        FxRequestId = fxRequestId,
                        IsApproved = !Convert.ToBoolean(attachmentRejectedStatus),
                        Reason = attachmentRejectedReason,
                        FxAttachmentTypeName = item.Id
                    }, user);
                }
                await _fxRequestService.AppraiseFxRequestFormAsync(fxRequestId, true, Reviewer2ApproverMessage, TED_APPROVER, user);
                return new JsonResult("Success");
            }
            catch (Exception e)
            {
                _logger.LogError(@"Error Occurred While Running @ FXRequest\TEDRequestReview OnPostApproveFxRequestFormAsync : \n" + e.Message);
                return BadRequest(e.Message);
            }
        }


        public async Task<IActionResult> OnPostRejectFxRequestFormAsync(int fxRequestId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            AllAttachmentTypes = _fxRequestService.GetAllFxAttachmentTypes().Where(x => !x.IsInternal).ToList();
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to save appraisal for form with fxRequestId: {fxRequestId}",
                UserId = user.Id
            });
            try
            {
                var data = HttpContext.Request.Form;
                foreach (var item in AllAttachmentTypes)
                {
                    string attchid = item.Id + "_id";
                    string attchrejected = item.Id + "_rejected";
                    string attchreason = item.Id + "_reason";
                    attchid = attchid.Replace(' ', '_');
                    attchrejected = attchrejected.Replace(' ', '_');
                    attchreason = attchreason.Replace(' ', '_');

                    var attachmentId = data.FirstOrDefault(x => x.Key == attchid).Value;
                    var attachmentRejectedStatus = data.FirstOrDefault(x => x.Key == attchrejected).Value;
                    var attachmentRejectedReason = data.FirstOrDefault(x => x.Key == attchreason).Value;
                    await _fxRequestService.AppraiseAttachmentAndAddCommunicationAsync(new FxAttachment
                    {
                        Id = Convert.ToInt32(attachmentId),
                        FxRequestId= fxRequestId,
                        IsApproved = !Convert.ToBoolean(attachmentRejectedStatus),
                        Reason = attachmentRejectedReason,
                        FxAttachmentTypeName= item.Id
                    }, user);
                }
                await _fxRequestService.AppraiseFxRequestFormAsync(fxRequestId, false, Reviewer2ApproverMessage, TED_APPROVER, user);
                return new JsonResult("Success");
            }
            catch (Exception e)
            {
                _logger.LogError(@"Error Occurred While Running @ FXRequest\TEDRequestReview OnPostRejectFxRequestFormAsync : \n" + e.Message);
                return BadRequest(e.Message);
            }
        }


        public async Task<IActionResult> OnPostApproveAttachmentAsync(int attachmentid)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to save appraisal for attachment with attachmentid: {attachmentid}",
                UserId = user.Id
            });
            try
            {
                await _fxRequestService.AppraiseAttachmentAsync(attachmentid, true, user);
                return new JsonResult("Success");
            }
            catch (Exception e)
            {
                _logger.LogError(@"Error Occurred While Running @ FXRequest\TEDRequestReview OnPostApproveAttachmentAsync : \n" + e.Message);
                return BadRequest(e.Message);
            }
        }


        public async Task<IActionResult> OnPostRejectAttachmentAsync(int attachmentid)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to save appraisal for attachment with attachmentid: {attachmentid}",
                UserId = user.Id
            });
            try
            {
                await _fxRequestService.AppraiseAttachmentAsync(attachmentid, false, user);
                return new JsonResult("Success");
            }
            catch (Exception e)
            {
                _logger.LogError(@"Error Occurred While Running @ FXRequest\TEDRequestReview OnPostApproveAttachmentAsync : \n" + e.Message);
                return BadRequest(e.Message);
            }
        }
    }
}
