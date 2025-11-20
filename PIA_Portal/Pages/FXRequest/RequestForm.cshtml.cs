using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PIA_Model.Helper;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PIA_Portal.Pages.FXRequest
{
    [PermissionAuthorize("ViewFxRequestForm")]
    public class RequestFormModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IFxRequestService _fxRequestService;

        private readonly long _fileSizeLimit;
        private readonly string[] _permittedExtensions = { ".pdf" };
        private readonly string _targetFilePath;

        public RequestFormModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            IFxRequestService fxRequestService, IConfiguration config)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _fxRequestService = fxRequestService;
            _fileSizeLimit = config.GetValue<long>("FileSizeLimit");
            _targetFilePath = config.GetValue<string>("StoredFxFilesPath");
        }

        public bool FormIsReadOnly { get; set; } = false;
        public bool IsNewForm { get; set; } = false;
        public bool IsFullyReadOnly { get; set; } = false;
        [BindProperty] public FxRequest FxRequest { get; set; }
        public List<FxAttachment> AllAttachments { get; set; }
        public List<FxCurrency> FxCurrencies { get; set; }
        public List<FxAttachmentType> AllAttachmentTypes { get; set; }
        public string Error { get; set; }


        public async Task<IActionResult> OnGetAsync(int? fxRequestId, bool isFullyReadOnly = false, string error = "'_'")
        {
            Error = error;
            IsFullyReadOnly = isFullyReadOnly;
            var user = await _userMgmtService.GetUserAsync(User);
            if (user.IsInternalUser)
                IsFullyReadOnly = true;
            AllAttachmentTypes = _fxRequestService.GetAllFxAttachmentTypes().Where(x => !x.IsInternal).ToList();
            FxCurrencies = _fxRequestService.GetAllCurrencies().ToList();
            IsNewForm = fxRequestId == null || fxRequestId == default(int);
            if (!IsNewForm)
            {
                FxRequest = await _fxRequestService.GetAll(user).Include(x => x.FxCurrency).Include(x => x.FxAttachments).FirstOrDefaultAsync(x => x.Id == fxRequestId);
                if (FxRequest == null)
                    return new NotFoundResult();
                if (FxRequest.Stage != nameof(WorkflowStages.FI_CORRECTION))
                    IsFullyReadOnly = true;
                AllAttachments = FxRequest.FxAttachments.ToList();
                FormIsReadOnly = FxRequest.IsFormInputDetailsApproved == true;
            }
            return Page();
        }

        public async Task<IActionResult> OnGetDownloadAttachmentAsync(int? id)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            if (id == null)
                return Content("filename not present");
            var attachment = await _fxRequestService.GetFxAttachmentById(id.Value);
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), attachment.FileLocation);

            var memory = new MemoryStream();
            using (var stream = new FileStream(fullPath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Edit Inspection Page",
                ActivityDetail = $"User attempted to download file with ID: {id}",
                UserId = user.Id
            });
            memory.Position = 0;
            return File(memory, ContentTypeGetter.GetContentType(attachment.TrustedFileNameForFileStorage), Path.GetFileName(fullPath));
        }

        [PermissionAuthorize("FillFxRequestForm")]
        public async Task<IActionResult> OnPostAsync()
        {
            string error = "";
            try
            {
                var user = await _userMgmtService.GetUserAsync(User);
                AllAttachmentTypes = _fxRequestService.GetAllFxAttachmentTypes().Where(x => !x.IsInternal).ToList();
                var data = HttpContext.Request.Form;
                bool isNewFxRequest = FxRequest.Id == 0 || FxRequest.Id == default;
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "FX Request Form Page",
                    ActivityDetail = isNewFxRequest ? $"User attempted to save new FxRequest" : $"User attempted to save FxRequest with id ==>{FxRequest.Id}",
                    UserId = user.Id
                });
                if (isNewFxRequest)
                {
                    var newFxRequest = await _fxRequestService.CreateFxRequestAsync(FxRequest, user);
                    if (newFxRequest != null)
                    {
                        foreach (var item in AllAttachmentTypes)
                        {
                            var file = data.Files.FirstOrDefault(x => x.Name?.ToLower() == item.Id.ToLower());
                            bool isFileNull = file == null || file.Length == 0;
                            if (isFileNull)
                                await _fxRequestService.CreateFxAttachmentWithoutFileAsync(new FxAttachment
                                {
                                    FxAttachmentTypeName = item.Id,
                                    FxRequestId = FxRequest.Id
                                }, user.Id);
                            else
                                error += await FileUploadAsync(0, item.Id, file, FxRequest.FxRequestNumber, FxRequest.Id);
                        }
                    }
                }
                else
                {
                    var updatedfxRequest = await _fxRequestService.UpdateFxRequestAsync(FxRequest, user);
                    foreach (var item in updatedfxRequest.FxAttachments.Where(x => x.IsApproved != true))
                    {
                        var file = data.Files.FirstOrDefault(x => x.Name == item.FxAttachmentTypeName);
                        bool isFileNull = file == null || file.Length == 0;
                        if (isFileNull)
                            await _fxRequestService.UpdateFxAttachmentWithoutFileAsync(item.FxAttachmentTypeName, FxRequest.Id, user.Id);
                        else
                            error += await FileUploadAsync(0, item.FxAttachmentTypeName, file, updatedfxRequest.FxRequestNumber, updatedfxRequest.Id);
                    }
                }
            }
            catch (System.Exception ex)
            {
                error = ex.Message;
            }
            error = string.IsNullOrWhiteSpace(error)? "none" : error;
            return RedirectToPage("./RequestForm", new { fxRequestId = default(int), isFullyReadOnly = false, error = "'" + error + "'" });
        }

        private async Task<string> FileUploadAsync(int? chunk, string name, IFormFile file, string fxRequestNumber, int fxRequestId)
        {
            var normalisedName = name.Replace('/', '_');
            if (file.Length > _fileSizeLimit) return "This file is bigger than the file limit. ";

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string trustedFileNameForFileStorage = name.ToLower() == "others" ? System.Net.WebUtility.HtmlEncode(file.FileName)
                : System.Net.WebUtility.HtmlEncode(normalisedName) + ext;

            var errors = "";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), _targetFilePath, $"FxRequest - {fxRequestNumber}");
            chunk = chunk ?? 0;
            var user = await _userMgmtService.GetUserAsync(User);
            errors += await _fxRequestService.AddFileAttachmentAsync(new FxAttachment()
            {
                FxAttachmentTypeName = name,
                TrustedFileNameForFileStorage = trustedFileNameForFileStorage,
                FileLocation = Path.Combine(filePath, trustedFileNameForFileStorage),
                FxRequestId = fxRequestId,
            }, file, chunk, filePath, user.Id, _permittedExtensions);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to upload attachment with filename: {name} for Fx Request form with id: {fxRequestId}",
                UserId = user.Id
            });
            if (!string.IsNullOrWhiteSpace(errors)) return errors;
            //return "chunk uploaded";
            return errors;
        }
    }
}
