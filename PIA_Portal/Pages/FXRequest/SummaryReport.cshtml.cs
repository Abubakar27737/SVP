using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PIA_Model.Helper;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using PIA_Portal.Pages.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PIA_Portal.Pages.FXRequest
{
    [PermissionAuthorize("ViewSummaryFxReport")]
    public class SummaryReportModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IFxRequestService _fxRequestService;

        protected readonly ILogger<SummaryReportModel> _logger;

        public SummaryReportModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            IFxRequestService fxRequestService, ILogger<SummaryReportModel> logger)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _fxRequestService = fxRequestService;
            _logger = logger;
        }

        public List<FIStats> FIStats { get; set; }
        public FxDashboardCardsViewModel DCVM { get; set; }

        public async Task<IActionResult> OnGet()
        {
            var user = await _userMgmtService.GetUserAsync(User);

            FIStats = await _fxRequestService.GetFIStats();
            var fxRequestQuery = _fxRequestService.GetAll(user);
            var totalApprovalBalance = await _fxRequestService.GetRemainingApprovalBalanceAsync(user);

            DCVM = new FxDashboardCardsViewModel()
            {
                TotalNoOfApprovedFXRequests = fxRequestQuery.Count(x => x.ApprovalStatus == nameof(WorkflowStatus.APPROVED)),
                TotalNoOfPendingFXRequests = fxRequestQuery.Count(x => x.ApprovalStatus == nameof(WorkflowStatus.PENDING)),
                TotalNoOfRejectedFXRequests = fxRequestQuery.Count(x => x.ApprovalStatus == nameof(WorkflowStatus.REJECTED)),
                TotalNoOfFXRequests = fxRequestQuery.Count(),
                TotalAmountOfApprovedFXRequests = await fxRequestQuery.Where(x => x.ApprovalStatus == nameof(WorkflowStatus.APPROVED)).SumAsync(x => x.DollarEquivalentAmount),
                TotalAmountOfPendingFXRequests = await fxRequestQuery.Where(x => x.ApprovalStatus == nameof(WorkflowStatus.PENDING)).SumAsync(x => x.DollarEquivalentAmount),
                TotalAmountOfRejectedFXRequests = await fxRequestQuery.Where(x => x.ApprovalStatus == nameof(WorkflowStatus.REJECTED)).SumAsync(x => x.DollarEquivalentAmount),
                TotalAmountOfFXRequests = await fxRequestQuery.SumAsync(x => x.DollarEquivalentAmount),
                TotalApprovalBalance = totalApprovalBalance.ToString("C")
            };

            return Page();
        }
    }
}
