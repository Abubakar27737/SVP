using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Portal.Pages.ViewModels;
using Microsoft.AspNetCore.Identity;
using PIA_Model.Services.PermissionsHelper;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace PIA_Portal.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IUserManagementService _userMgmtService;
        private IWorkflowCommunicationService _wfCommService;
        private IInstitutionService _instService;
        private IAuditTrailService _auditTrailService;
        private IAuthorizationService AuthorizationService;
        private readonly SignInManager<PIAUser> _signInManager;
        protected readonly ILogger<IndexModel> _logger;

        //private readonly IEmailSender _emailSender;

        public string DashboardOverviewPermissionStatus { get; set; }

        public IndexModel(IRFIDetailsService rfiDetailsService, ILogger<IndexModel> logger, IAuthorizationService _AuthorizationService,
            IAuditTrailService auditTrailService, IUserManagementService userMgmtService, IWorkflowCommunicationService wfCommService,
            IInstitutionService instService, SignInManager<PIAUser> signInManager, IEmailSender emailSender)
        {
            AuthorizationService = _AuthorizationService;
            _rfiDetailsService = rfiDetailsService;
            _auditTrailService = auditTrailService;
            _logger = logger;
            _userMgmtService = userMgmtService;
            _wfCommService = wfCommService;
            _instService = instService;
            _signInManager = signInManager;
            //_emailSender = emailSender;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            //await _emailSender.SendEmailAsync(
            //                    "joobaigbona@cbn.gov.ng",
            //                    "NEW SVP WORKFLOW TASK",
            //                    $"Testing if email is still working");
            if ((await AuthorizationService.AuthorizeAsync(User, "PermissionViewDashboard")).Succeeded)
            {
                var user = await _userMgmtService.GetUserAsync(User);
                if (!user.IsInternalUser)
                {
                    var inst = await _instService.FindInstitutionByIdAsync(user.InstitutionCode);
                    if (string.IsNullOrWhiteSpace(inst.DaemonUsername) || string.IsNullOrWhiteSpace(inst.DaemonPassword))
                    {
                        if (!(await AuthorizationService.AuthorizeAsync(User, "PermissionCreateUsers")).Succeeded)
                        {
                            await _signInManager.SignOutAsync();
                            return RedirectToPage("/Account/Logout", new { area = "Identity" });
                        }
                        return RedirectToPage("/SaveDaemonCredentials");
                    }
                }
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "Dashboard Page",
                    ActivityDetail = "Attempted to access Dashboard Page",
                    UserId = user.Id
                });
                return Page();
            }
            else
            {
                return RedirectToPage("/FXRequest/Dashboard");
            }
        }

        [PermissionAuthorize("ViewDashboard")]
        public async Task<IActionResult> OnGetCardStatisticsAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var rfis = _wfCommService.GetAllDistinctRFI_IDsFromAllCommunicationsMadeByUser(user.Id);
            await SetDashoardVariablesBasedOnPermissionAsync();
            DashboardCardsViewModel dcVM = new DashboardCardsViewModel()
            {
                TotalNoOfApprovedRFIs = _rfiDetailsService.GetTotalNoOfApprovedRFIs(DashboardOverviewPermissionStatus, user, rfis),
                TotalNoOfPendingRFIs = _rfiDetailsService.GetTotalNoOfPendingRFIs(DashboardOverviewPermissionStatus, user, rfis),
                TotalNoOfUnAssignedRFIs = _rfiDetailsService.GetTotalNoOfUnAssignedRFIs(DashboardOverviewPermissionStatus, user, rfis),
                TotalNoOfRejectedRFIs = _rfiDetailsService.GetTotalNoOfRejectedRFIs(DashboardOverviewPermissionStatus, user, rfis),
                TotalNoOfRFIs = _rfiDetailsService.GetTotalNoOfRFIs(DashboardOverviewPermissionStatus, user, rfis)
            };
            return new JsonResult(dcVM);
        }

        [PermissionAuthorize("ViewDashboard")]
        public async Task<IActionResult> OnGetWavyChartAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            var rfis = _wfCommService.GetAllDistinctRFI_IDsFromAllCommunicationsMadeByUser(user.Id);
            await SetDashoardVariablesBasedOnPermissionAsync();
            var approvedRFIs = await _rfiDetailsService.GroupRFIDetailsByStatusAndMonthAsync(WorkflowStatus.APPROVED.ToString(), DashboardOverviewPermissionStatus, user, rfis);
            var pendingRFIs = await _rfiDetailsService.GroupRFIDetailsByStatusAndMonthAsync(WorkflowStatus.PENDING.ToString(), DashboardOverviewPermissionStatus, user, rfis);
            var rejectedRFIs = await _rfiDetailsService.GroupRFIDetailsByStatusAndMonthAsync(WorkflowStatus.REJECTED.ToString(), DashboardOverviewPermissionStatus, user, rfis);
            //var returnedMonths = new List<string> { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            List<decimal> approvedCounts = new List<decimal>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            List<decimal> pendingCounts = new List<decimal>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            List<decimal> rejectedCounts = new List<decimal>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            foreach (var rfi in approvedRFIs)
            {
                var relativePosition = ((rfi.Key - 1) - (DateTime.Now.Month)) > 0 ? ((rfi.Key - 1) - (DateTime.Now.Month)) : 12 + ((rfi.Key - 1) - (DateTime.Now.Month));
                approvedCounts.RemoveAt(relativePosition);
                approvedCounts.Insert(relativePosition, rfi.Count());
            }
            foreach (var rfi in pendingRFIs)
            {
                var relativePosition = ((rfi.Key - 1) - (DateTime.Now.Month)) > 0 ? ((rfi.Key - 1) - (DateTime.Now.Month)) : 12 + ((rfi.Key - 1) - (DateTime.Now.Month));
                pendingCounts.RemoveAt(relativePosition);
                pendingCounts.Insert(relativePosition, rfi.Count());
            }
            foreach (var rfi in rejectedRFIs)
            {
                var relativePosition = ((rfi.Key - 1) - (DateTime.Now.Month)) > 0 ? ((rfi.Key - 1) - (DateTime.Now.Month)) : 12 + ((rfi.Key - 1) - (DateTime.Now.Month));
                rejectedCounts.RemoveAt(relativePosition);
                rejectedCounts.Insert(relativePosition, rfi.Count());
            }
            var result = new JsonResult(new { ac = approvedCounts, pc = pendingCounts, rc = rejectedCounts, rm = GetMonthsForGraph() });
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

        private async Task SetDashoardVariablesBasedOnPermissionAsync()
        {
            if ((await AuthorizationService.AuthorizeAsync(User, "PermissionCBNDashboardOverview")).Succeeded)
                DashboardOverviewPermissionStatus = "CBNOverview";
            else if ((await AuthorizationService.AuthorizeAsync(User, "PermissionInstitutionDashboardOverview")).Succeeded)
                DashboardOverviewPermissionStatus = "InstitutionOverview";
            else
                DashboardOverviewPermissionStatus = "";
        }

        //public async Task OnPostFileUploadAsync(IFormFile file)
        //{
        //    var j = await _trmsService.UploadAttachment(file);
        //}
    }
}
