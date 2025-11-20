using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Models;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Areas.Identity.Pages.Account.Users
{
    public class DetailsModel : PageModel
    {
        private readonly UserManager<PIAUser> _userManager;

        public DetailsModel(UserManager<PIAUser> userManager)
        {
            _userManager = userManager;
        }

        public PIAUser user { get; set; }
        public bool DeletePage { get; set; }

        [PermissionAuthorize("ViewAllUsers")]
        public async Task<IActionResult> OnGetAsync(string userID, string deletePage)
        {
            if (userID == null)
            {
                return NotFound();
            }
            if (!String.IsNullOrEmpty(deletePage))
            {
                this.DeletePage = true;
            }
            user = await _userManager.FindByIdAsync(userID);

            if (user == null)
            {
                return NotFound();
            }
            return Page();
        }

        [PermissionAuthorize("DeactivateUser")]
        public async Task<IActionResult> OnPostAsync(string userID)
        {
            if (userID == null)
            {
                return NotFound();
            }

            user = await _userManager.FindByIdAsync(userID);

            if (user != null)
            {
                user.IsActive = false;
                await _userManager.UpdateAsync(user);
            }

            return RedirectToPage("./Index");
        }
    }
}
