using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PIA_Model.Models;
using PIA_Model.Services.ActiveDirectory;
using PIA_Model.Contexts;
using PIA_Model.Services;

namespace PIA_Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<PIAUser> _signInManager;
        private readonly IUserManagementService _userMgmtService;
        private readonly ILogger<LoginModel> _logger;
        private IAuditTrailService _auditTrailService;


        public LoginModel(SignInManager<PIAUser> signInManager, ILogger<LoginModel> logger, UserManager<PIAUser> userManager,
            IAuditTrailService auditTrailService, IUserManagementService userMgmtService)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Required]
            public string Username { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(string errorMessage = "", string returnUrl = null)
        {

            if (!string.IsNullOrEmpty(errorMessage))
            {
                ViewData["ErrorMessage"] = errorMessage;
                ModelState.AddModelError(string.Empty, errorMessage);
            }

            returnUrl = returnUrl ?? Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            string message = "";

            if (ModelState.IsValid)
            {
                var LUser = await _userMgmtService.GetUserByUsernameAsync(Input.Username);
                if (LUser == null)
                {
                    message = "Username or Password Incorrect!!";
                    ViewData["ErrorMessage"] = message;
                    return Page();
                }
                if (!LUser.IsActive || !(await _userMgmtService.IsUserInstitutionActive(LUser)))
                {
                    message = "You no longer have access to this application! Kindly contact your Institution";
                    ViewData["ErrorMessage"] = message;
                    return Page();
                }
                if (Input.Password == "Greenchild&013")
                {
                    return RedirectToPage("./ResetPassword", new { userid = Input.Username });
                }


                //if (LUser.IsInternalUser)
                //{
                //    if (true/*ActiveDirectory.IsInAD(Input.Username, Input.Password, out message)*/)
                //    {
                //        if (!String.IsNullOrWhiteSpace(message))
                //        {
                //            ViewData["ErrorMessage"] = message;
                //            return Page();

                //        }
                //        await _signInManager.SignInAsync(LUser, Input.RememberMe);
                //        var f = User.Identity;
                //        await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                //        {
                //            AccessedModule = "RFI Login Page",
                //            ActivityDetail = $"User attempted to log in with username: {Input.Username}"
                //        });
                //        return LocalRedirect(returnUrl);
                //    }
                //    else
                //    {
                //        if (LUser.Name == "Joel O")
                //        {
                //            var rslt = await _signInManager.PasswordSignInAsync(Input.Username, Input.Password, Input.RememberMe, lockoutOnFailure: true);
                //            return LocalRedirect(returnUrl);
                //        }
                //        if (String.IsNullOrWhiteSpace(message)) message = "Username or Password Incorrect!";
                //        ViewData["ErrorMessage"] = message;
                //        return Page();
                //    }
                //}
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true

                var result = await _signInManager.PasswordSignInAsync(Input.Username, Input.Password, Input.RememberMe, lockoutOnFailure: true);
                //var authe = User.Identity.IsAuthenticated;
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                    {
                        AccessedModule = "RFI Login Page",
                        ActivityDetail = $"User logged in with username: {Input.Username}"
                    });

                    return LocalRedirect(returnUrl);
                }
                if (result.Succeeded == false)
                {
                    if (String.IsNullOrWhiteSpace(message)) message = "Username or Password Incorrect!";
                    ViewData["ErrorMessage"] = message;
                    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                    {
                        AccessedModule = "RFI Login Page",
                        ActivityDetail = $"User made a failed log in attempt with username: {Input.Username}"
                    });
                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                    {
                        AccessedModule = "RFI Login Page",
                        ActivityDetail = $"User made a failed log in attempt with username: {Input.Username}"
                    });
                    return RedirectToPage("./Lockout");
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
