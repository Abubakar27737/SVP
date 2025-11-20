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
using Microsoft.Extensions.Logging;
using PIA_Model.Contexts;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.ActiveDirectory;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Areas.Identity.Pages.Account.Users
{
    public class InputUserModel
    {
        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "Full name")]
        public string Name { get; set; }

        public string EmployeeId { get; set; }

        public string Title { get; set; }
                
        [DataType(DataType.Text)]
        [Display(Name = "Institution")]
        public string InstitutionCode { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        //public bool IsActive { get; set; }

        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "UserType")]
        public string UserType { get; set; }

    }

    [PermissionAuthorize("ViewAllUsers")]
    public class IndexModel : PageModel
    {
        
        //private readonly PIADbContext _context;
        private readonly ILogger<IndexModel> _logger;
        private readonly IUserManagementService _userMgmtService;
        private readonly IInstitutionService _institutionService;
        private readonly IEmailSender _emailSender;

        public IndexModel(IUserManagementService userMgmtService, IInstitutionService institutionService, ILogger<IndexModel> logger, IEmailSender emailSender)
        {
            _userMgmtService = userMgmtService;
            _institutionService = institutionService;
            _logger = logger;
            _emailSender = emailSender;
        }

        public PIAUser user;
        public IList<PIAUser> AllUsers;
        [BindProperty]
        public InputUserModel Input { get; set; }

        public async Task OnGetAsync()
        {
            user = await _userMgmtService.GetUserAsync(User);
            ViewData["InstitutionCode"] = new SelectList(_institutionService.GetAll(), "InstitutionCode", "Name");


            AllUsers = _userMgmtService.GetAllUsers().ToList();
            if (!user.IsInternalUser)
            {
                AllUsers = AllUsers.Where(c => c.InstitutionCode == user.InstitutionCode).ToList();
            }

            foreach (var auser in AllUsers)
            {
                auser.CreatedBy = (await _userMgmtService.GetUserByIdAsync(auser.CreatedBy)).UserName;
            }
        }

        [PermissionAuthorize("CreateUsers")]
        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            user = await _userMgmtService.GetUserAsync(User);
            returnUrl = returnUrl ?? Url.Content("~/");
            var allErrors = "";
            if (ModelState.IsValid)
            {
                try
                {
                    if (!user.IsInternalUser) Input.InstitutionCode = user.InstitutionCode;
                    if (Input.UserType == "Internal") Input.InstitutionCode = "00001";
                    var result = await _userMgmtService.CreateUserAsync(user, Input.EmployeeId, Input.Title, Input.Username, Input.Email, Input.PhoneNumber,
                                                                                   Input.Name, Input.InstitutionCode, (Input.UserType == "Internal"));
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User created a new account without password.");
                        var newlyCreatedUser = await _userMgmtService.GetUserByUsernameAsync(Input.Username);
                        //if (Input.UserType != "Internal")
                        //{
                            var code = await _userMgmtService.GeneratePasswordResetTokenAsync(newlyCreatedUser);
                            var callbackUrl = Url.Page(
                                "/Account/ResetPassword",
                                pageHandler: null,
                                values: new { code },
                                protocol: Request.Scheme);

                            await _emailSender.SendEmailAsync(Input.Email, "Complete your Registration",
                                $"<p> You have just been created on the Stakeholders Validation Portal. </p>Please complete your account registration by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>. <p>Your username is: {Input.Username}</p>");
                        //}

                        //string text = (Input.UserType == "Internal") ? $"<p>Dear Sir/Madam</p><p> You have just been created on the PIA Portal. </p><p> Kindly Login using your domain credentials. </p><p> Please contact IT if you have difficulties signing in. </p> <p> Best Regards </p> "
                        //    : $"<p>Dear Sir/Madam</p><p> Your Username is {Input.Username}</p> <p>Your Password on the PIA Portal has been set to </p><p> Greenchild$01 </p><p> Kindly Login to  reset your password </p> <p> Best Regards </p> ";
                        //string subject = $"User Creation";
                        //await _emailSender.SendEmailAsync(Input.Email, subject, text);
                        return new JsonResult(new { result, newlyCreatedUser.Id });
                    }
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                        allErrors += $". {error.Description}";
                    }
                }
                catch (Exception ex)
                {
                    return new BadRequestObjectResult(ex);
                }
            }

            // If we got this far, something failed, redisplay form
            return new JsonResult(allErrors);
        }

        //public async Task<IActionResult> OnGetSearchADAsync(string ADsan)
        //{
        //    user = await _userMgmtService.GetUserAsync(User);
        //    if (user.IsInternalUser)
        //    {
        //        string message = "";
        //        var ADObject = ActiveDirectory.SearchAD(ADsan, out message);
        //        if (ADObject == null)
        //        {
        //            return NotFound();
        //        }
        //        var name = (ADObject["name"].Count > 0) ? ADObject["name"][0] : "";
        //        var employeeid = (ADObject["employeeid"].Count > 0) ? ADObject["employeeid"][0] : "";
        //        var title = (ADObject["title"].Count > 0) ? ADObject["title"][0] : "";
        //        var mail = (ADObject["mail"].Count > 0) ? ADObject["mail"][0] : "";
        //        var username = (ADObject["samaccountname"].Count > 0) ? ADObject["samaccountname"][0] : "";
        //        var phone = (ADObject["telephonenumber"].Count > 0) ? ADObject["telephonenumber"][0] : "";
        //        return new JsonResult(new { nm = name, eid = employeeid, tle = title, ml = mail, unm = username, phn = phone });
        //    }
        //    return Unauthorized();
        //}
    }
}
