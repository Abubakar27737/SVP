using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Helper.TRMS;
using PIA_Model.Services;
using System.Threading.Tasks;

namespace PIA_Portal.Pages.NXP
{
    public class PendingShipmentsModel : PageModel
    {
        private TRMSService _trmsService;
        private IUserManagementService _userMgmtService;

        public PendingShipmentsModel(TRMSService trmsService, IUserManagementService userMgmtService)
        {
            _trmsService = trmsService;
            _userMgmtService = userMgmtService;
        }

        public TRMSSummaryShipmentResponse TRMSSummaryShipmentResponse { get; set; }
        public string ErrorMessage { get; set; }
        [BindProperty] public string Search { get; set; }
        [BindProperty] public int PageNo { get; set; } = 0;


        public async Task OnGet(int pageNo = 0)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var response = await _trmsService.GetSummaryShipment(user.InstitutionCode, page: pageNo);
            TRMSSummaryShipmentResponse = response.Result;
            ErrorMessage = response.ErrorMessage;
        }


        public async Task<IActionResult> OnPost(int pageNo = 0)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var response = await _trmsService.GetSummaryShipment(user.InstitutionCode, page: PageNo, search: Search);
            TRMSSummaryShipmentResponse = response.Result;
            ErrorMessage = response.ErrorMessage;
            return Page();
        }
    }
}
