using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PIA_Model.Models;
using PIA_Model.Services;

namespace PIA_Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<PIAUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;
        private readonly IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;

            public LogoutModel(SignInManager<PIAUser> signInManager, ILogger<LogoutModel> logger, IAuditTrailService auditTrailService,
                IUserManagementService userMgmtService)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Logout Page",
                ActivityDetail = $"User attempted to log out",
                UserId = user.Id
            });
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return Page();
            }
        }
    }
}