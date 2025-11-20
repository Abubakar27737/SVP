using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Portal.Pages.ViewModels;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using System.Linq;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.FXRequest
{
    [PermissionAuthorize("ViewFxDashboard")]
    public class DashboardModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IFxRequestService _fxRequestService;

        public DashboardModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService, IFxRequestService fxRequestService)
        {
            _auditTrailService = auditTrailService;
            _userMgmtService = userMgmtService;
            _fxRequestService = fxRequestService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            bool isTedUser = User.IsInRole("TED REVIEWER") || User.IsInRole("TED APPROVER");
            bool isFmdUser = User.IsInRole("FMD APPROVER");
            bool hasCurrencyBeenUpdatedInTheLast24Hours = _fxRequestService.GetAllCurrencies().Any(x => x.ModifiedDate > DateTime.Now.AddDays(-1));
            if (!hasCurrencyBeenUpdatedInTheLast24Hours && isFmdUser /*|| isTedUser*/)
            {
                return RedirectToPage("/Configurations/FXCurrency");
            }
            //else
            //if (isFmdUser)
            //{
            //    return RedirectToPage("/Configurations/FXCurrency");
            //}
            //else
            //{
            //    return RedirectToPage("/Account/Login", new { area= "Identity", errorMessage = "You are unable to login until CBN FMD updates the rates!" });
            //}
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Dashboard Page",
                ActivityDetail = "Attempted to access FX Request Dashboard Page",
                UserId = user.Id
            });
            return Page();
        }

        public async Task<IActionResult> OnGetCardStatisticsAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var fxRequestQuery = _fxRequestService.GetAll(user);
            var totalApprovalBalance = await _fxRequestService.GetRemainingApprovalBalanceAsync(user);

            FxDashboardCardsViewModel dcVM = new FxDashboardCardsViewModel()
            {
                TotalNoOfApprovedFXRequests = fxRequestQuery.Count(x => x.ApprovalStatus == nameof(WorkflowStatus.APPROVED)),
                TotalNoOfPendingFXRequests = fxRequestQuery.Count(x => x.ApprovalStatus == nameof(WorkflowStatus.PENDING)),
                TotalNoOfRejectedFXRequests = fxRequestQuery.Count(x => x.ApprovalStatus == nameof(WorkflowStatus.REJECTED)),
                TotalNoOfFXRequests = fxRequestQuery.Count(),
                TotalApprovalBalance = totalApprovalBalance.ToString("C")
            };
            return new JsonResult(dcVM);
        }

        public async Task<IActionResult> OnGetWavyChartAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);

            var approvedRFIs = await _fxRequestService.GroupFxRequestsByStatusAndMonthAsync(nameof(WorkflowStatus.APPROVED), user);
            var rejectedRFIs = await _fxRequestService.GroupFxRequestsByStatusAndMonthAsync(nameof(WorkflowStatus.REJECTED), user);

            List<decimal> approvedCounts = new List<decimal>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            List<decimal> rejectedCounts = new List<decimal>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            foreach (var rfi in approvedRFIs)
            {
                var relativePosition = ((rfi.Key - 1) - (DateTime.Now.Month)) > 0 ? ((rfi.Key - 1) - (DateTime.Now.Month)) : 12 + ((rfi.Key - 1) - (DateTime.Now.Month));
                approvedCounts.RemoveAt(relativePosition);
                approvedCounts.Insert(relativePosition, rfi.Count());
            }
            foreach (var rfi in rejectedRFIs)
            {
                var relativePosition = ((rfi.Key - 1) - (DateTime.Now.Month)) > 0 ? ((rfi.Key - 1) - (DateTime.Now.Month)) : 12 + ((rfi.Key - 1) - (DateTime.Now.Month));
                rejectedCounts.RemoveAt(relativePosition);
                rejectedCounts.Insert(relativePosition, rfi.Count());
            }
            var result = new JsonResult(new { ac = approvedCounts, rc = rejectedCounts, rm = GetMonthsForGraph() });
            return result;
        }

        private List<string> GetMonthsForGraph()
        {
            var ThisMonth = DateTime.Now.Month;
            var returnedMonths = new List<string>();
            var allMonths = new List<string> { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            for (int i = ThisMonth; i > (ThisMonth - 12); i--)
            {
                returnedMonths.Add(allMonths.ElementAt(i + 11));
            }
            returnedMonths.Reverse();
            return returnedMonths;
        }
    }
}
