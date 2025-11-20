using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Models;

namespace PIA_Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<PIAUser> _userManager;
        private readonly IEmailSender _emailSender;
        private IAuthorizationService AuthorizationService;
        private PIAUser LUser;

        public ResetPasswordModel(UserManager<PIAUser> userManager, IAuthorizationService _AuthorizationService, IEmailSender emailSender)
        {
            _userManager = userManager;
            AuthorizationService = _AuthorizationService;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [HiddenInput]
            public string Username { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            public string Code { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(string userid, string code = null)
        {
            //if (!String.IsNullOrWhiteSpace(userid))
            //{
            //    LUser = await _userManager.FindByNameAsync(userid);
            //    Input = new InputModel { Email = LUser.Email, Username = userid };
            //    if ((await AuthorizationService.AuthorizeAsync(User, "PermissionResetPassword")).Succeeded)
            //    {
            //        return Page();
            //    }
            //    if (await _userManager.CheckPasswordAsync(LUser, "Greenchild$01"))
            //    {
            //        return Page();
            //    }
            //}
            //else
            //{
                  if (code == null)
                  {
                      return BadRequest("A code must be supplied for password reset.");
                  }
                  else
                  {
                      Input = new InputModel
                      {
                          Code = code
                      };
                      return Page();
                  }
            //}
            return RedirectToPage("./ResetPassword", new { error = "Error:An Error has occured; Contact the Administrator " });
        }

        public async Task<IActionResult> OnPostAsync()
        {
            PIAUser user = null;
            var resetCode = "";
            if (!ModelState.IsValid)
            {
                return Page();
            }

            //if (!String.IsNullOrWhiteSpace(Input.Username))
            //{
            //    if ((await _userManager.CheckPasswordAsync(LUser, "Greenchild$01")) || (await AuthorizationService.AuthorizeAsync(User, "PermissionResetPassword")).Succeeded)
            //    {
            //        user = await _userManager.FindByNameAsync(Input.Username);
            //        resetCode = await _userManager.GeneratePasswordResetTokenAsync(user);
            //        if ((await AuthorizationService.AuthorizeAsync(User, "PermissionResetPassword")).Succeeded)
            //        {
            //            var callbackUrl = Url.Page(
            //                "/Account/ConfirmEmail",
            //                pageHandler: null,
            //                values: new { code = resetCode },
            //                protocol: Request.Scheme);
            //            string text = $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.";
            //            string subject = $"PIA Portal Password Reset";
            //            await _emailSender.SendEmailAsync(user.Email, subject, text);
            //            return new JsonResult("Successful");
            //        }
            //    }
            //}
            //else
            //{
                  user = await _userManager.FindByEmailAsync(Input.Email);
                  resetCode = Input.Code;
            //}
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, resetCode, Input.Password);
            if (result.Succeeded)
            {
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }
    }
}
