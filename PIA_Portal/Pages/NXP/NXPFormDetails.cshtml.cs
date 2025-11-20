using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Helper.TRMS;
using PIA_Model.Services;
using System.IO;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PIA_Portal.Pages.NXP
{
    public class NXPFormDetailsModel : PageModel
    {
        private TRMSService _trmsService;
        private IUserManagementService _userMgmtService;
        private IRFIDetailsService _rfiDetailsService;
        private IInstitutionService _instService;

        public NXPFormDetailsModel(TRMSService trmsService, IUserManagementService userMgmtService,
            IRFIDetailsService rfiDetailsService, IInstitutionService instService)
        {
            _trmsService = trmsService;
            _userMgmtService = userMgmtService;
            _rfiDetailsService = rfiDetailsService;
            _instService = instService;
        }

        public TRMSNXPFormDetails TRMSNXPFormDetailsObj { get; set; }
        public string ErrorMessage { get; set; }
        public bool CanSendRFIToExporter { get; set; } = false;
        public bool ViewOnly { get; set; } = false;
        public bool IsSectorValid { get; set; }
        public bool IsOilBasedPIA { get; set; }


        public async Task OnGet(string applicationNumber, bool? viewOnly = null)
        {
            if(viewOnly == true) ViewOnly = true;
            var user = await _userMgmtService.GetUserAsync(User);
            var response = await _trmsService.GetNXPFormDetails(applicationNumber, user.InstitutionCode);
            TRMSNXPFormDetailsObj = response.Result;
            ErrorMessage = response.ErrorMessage;
            CanSendRFIToExporter = !_rfiDetailsService.DoesNXPFormHaveShipmentInWorkflow(applicationNumber);
            IsOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";
            if (IsOilBasedPIA)
            {
                IsSectorValid = TRMSNXPFormDetailsObj.responseResult.sector.Trim() == "NXP_OIL";
            }
            else
            {
                IsSectorValid = TRMSNXPFormDetailsObj.responseResult.sector.Trim() == "NXP_NON_OIL";
            }
            //var rfiDets = await _rfiDetailsService.GetRFIDetailsByNXPNumberAsync(applicationNumber);
            //CanSendRFIToExporter = rfiDets == null || !rfiDets.Shipments.Any(x => x.IsInspectionReport && x.IsActive && !x.HasLeftWorkflow);
        }


        public async Task<IActionResult> OnGetTRMSFileDownload(string fileId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var downloadResponse = await _trmsService.DownloadFileAttachment(fileId, user.InstitutionCode);
            string base64String = downloadResponse.Result?.responseResult?.data;

            // Decode the base64 string into a byte array
            byte[] bytes = Convert.FromBase64String(base64String);

            // Create a MemoryStream from the byte array and set its position to 0
            using (var stream = new MemoryStream(bytes))
            {
                stream.Position = 0;

                // Create a FileContentResult from the MemoryStream and specify the content type and file name
                var result = new FileContentResult(stream.ToArray(), downloadResponse.Result?.responseResult?.mimeType)
                {
                    FileDownloadName = downloadResponse.Result?.responseResult?.fileName
                };

                // Return the FileContentResult from the controller action
                return result;
            }
        }
    }
}
