using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PIA_Model.Helper.TRMS;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using System;
using PIA_Model.Models;

namespace PIA_Portal.Pages
{
    [PermissionAuthorize("CreateUsers")]
    public class SaveDaemonCredentialsModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IInstitutionService _instService;
        private IAuditTrailService _auditTrailService;
        protected readonly ILogger<SaveDaemonCredentialsModel> _logger;

        public string DashboardOverviewPermissionStatus { get; set; }

        public SaveDaemonCredentialsModel(ILogger<SaveDaemonCredentialsModel> logger, IAuditTrailService auditTrailService,
            IUserManagementService userMgmtService, IInstitutionService instService)
        {
            _auditTrailService = auditTrailService;
            _logger = logger;
            _userMgmtService = userMgmtService;
            _instService = instService;
        }

        [BindProperty] public string DaemonUsername { get; set; }
        [BindProperty] public string DaemonPassword { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);

            if (!string.IsNullOrWhiteSpace(DaemonUsername) && !string.IsNullOrWhiteSpace(DaemonPassword))
            {
                try
                {
                    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                    {
                        AccessedModule = "SaveDaemonCredentials Page",
                        ActivityDetail = $"Attempted to update Daemon user credentials for institution with code: {user.InstitutionCode}",
                        UserId = user.Id
                    });
                    await _instService.UpdateDaemonCredentialsAsync(DaemonUsername, DaemonPassword, user.InstitutionCode, user.Id);
                    _logger.LogInformation($"Daemon user credentials for institution with code: {user.InstitutionCode} updated successfully");

                    return new JsonResult("success");
                }
                catch (Exception ex)
                {
                    return new BadRequestObjectResult(ex);
                }
            }
            return new BadRequestObjectResult("username or password is empty!");
        }
    }
}
