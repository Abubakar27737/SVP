using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Helper.TRMS;
using PIA_Model.Services;
using System.Threading.Tasks;

namespace PIA_Portal.Pages.NXP
{
    public class PendingModel : PageModel
    {
        private TRMSService _trmsService;
        private IUserManagementService _userMgmtService;

        public PendingModel(TRMSService trmsService, IUserManagementService userMgmtService)
        {
            _trmsService = trmsService;
            _userMgmtService = userMgmtService;
        }

        public TRMSSummaryPendingNXPFormsResponse TRMSSummaryPendingNXPFormsResponse { get; set; }
        public string ErrorMessage { get; set; }
        [BindProperty] public string Search { get; set; }
        [BindProperty] public int PageNo { get; set; } = 0;


        public async Task OnGet(int pageNo = 0)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var response = await _trmsService.GetSummaryPendingNXPForms(SummaryNXPType.PENDING, user.InstitutionCode, page: pageNo);
            TRMSSummaryPendingNXPFormsResponse = response.Result;
            ErrorMessage = response.ErrorMessage;
        }


        public async Task<IActionResult> OnPost()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var response = await _trmsService.GetSummaryPendingNXPForms(SummaryNXPType.PENDING, user.InstitutionCode, page: PageNo, search: Search);
            TRMSSummaryPendingNXPFormsResponse = response.Result;
            ErrorMessage = response.ErrorMessage;
            return Page();
        }
    }
}
