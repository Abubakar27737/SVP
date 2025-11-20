using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Areas.Identity.Pages.Account.Manage
{
    public partial class IndexModel : PageModel
    {
        private readonly UserManager<PIAUser> _userManager;
        private readonly SignInManager<PIAUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly IInstitutionService _instService;

        public IndexModel(
            UserManager<PIAUser> userManager,
            SignInManager<PIAUser> signInManager,
            IEmailSender emailSender, IInstitutionService instService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _instService = instService;
        }

        [BindProperty]
        public string UserId { get; set; }

        public string Username { get; set; }

        public bool IsEmailConfirmed { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [DataType(DataType.Text)]
            [Display(Name = "Full name")]
            public string Name { get; set; }

            [Required]
            [DataType(DataType.Text)]
            [Display(Name = "FinancialInstitutionCode")]
            public string InstitutionCode { get; set; }

            [Required]
            [DataType(DataType.PhoneNumber)]
            [Display(Name = "Phone Number")]
            public string PhoneNumber { get; set; }

            public bool IsActive { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(string userID, string email = "")
        {
            var user = await _userManager.FindByIdAsync(userID);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }
            ViewData["FinancialInstitutionCode"] = new SelectList(_instService.GetAll(), "InstitutionCode", "Name");

            var userName = await _userManager.GetUserNameAsync(user);
            email = string.IsNullOrWhiteSpace(email)? await _userManager.GetEmailAsync(user) : email;
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

            Username = userName;
            this.UserId = userID;
            Input = new InputModel
            {
                Name = user.Name,
                InstitutionCode = user.InstitutionCode,
                IsActive = user.IsActive,
                Email = email,
                PhoneNumber = phoneNumber
            };

            IsEmailConfirmed = await _userManager.IsEmailConfirmedAsync(user);

            return Page();
        }

        [PermissionAuthorize("EditUsers")]
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByIdAsync(UserId);
            var adminUser = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with username '{Username}'.");
            }

            if (Input.Name != user.Name)
            {
                user.Name = Input.Name;
            }
            if (Input.InstitutionCode != user.InstitutionCode)
            {
                user.InstitutionCode = Input.InstitutionCode;
            }
            if (Input.IsActive != user.IsActive)
            {
                user.IsActive = Input.IsActive;
            }
            user.LastDateModified = DateTime.Now;
            user.LastModifiedBy = adminUser.Id;

            var email = await _userManager.GetEmailAsync(user);
            if (Input.Email != email)
            {
                var setEmailResult = await _userManager.SetEmailAsync(user, Input.Email);
                if (!setEmailResult.Succeeded)
                {
                    var userId = await _userManager.GetUserIdAsync(user);
                    throw new InvalidOperationException($"Unexpected error occurred setting email for user with ID '{userId}'.");
                }
            }

            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
            if (Input.PhoneNumber != phoneNumber)
            {
                var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
                if (!setPhoneResult.Succeeded)
                {
                    var userId = await _userManager.GetUserIdAsync(user);
                    throw new InvalidOperationException($"Unexpected error occurred setting phone number for user with ID '{userId}'.");
                }
            }
            await _userManager.UpdateAsync(user);

            //await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Your profile has been updated";
            return LocalRedirect("/Identity/Account/Users/Index");
        }

        public async Task<IActionResult> OnPostSendVerificationEmailAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }


            //var userId = await _userManager.GetUserIdAsync(user);
            //var email = await _userManager.GetEmailAsync(user);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new { userId = UserId, code = code },
                protocol: Request.Scheme);
            await _emailSender.SendEmailAsync(
                Input.Email,
                "Confirm your email",
                $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

            StatusMessage = "Verification email sent. Please check your email.";
            return RedirectToPage(new { userID = UserId, email = Input.Email });
        }
    }
}
