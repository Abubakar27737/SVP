using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.Configurations
{
    [PermissionAuthorize("ViewSystemData")]
    public class CountryDetailsModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        private IApplicationVariableService _appVariableService;

        public CountryDetailsModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService, IApplicationVariableService appVariableService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _appVariableService = appVariableService;
        }

        public Country Country { get; set; }
        public bool DeletePage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? countryId, string deletePage)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to view country details with id ==>{countryId}",
                UserId = user.Id
            });
            if (countryId == null)
            {
                return NotFound();
            }
            if (!String.IsNullOrEmpty(deletePage))
            {
                this.DeletePage = true;
            }
            Country = await _appVariableService.GetCountryById(countryId.Value);

            if (Country == null)
            {
                return NotFound();
            }
            return Page();
        }

        [PermissionAuthorize("DeactivateCountry")]
        public async Task<IActionResult> OnPostAsync(int? countryId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to deactivate Country with id ==>{countryId}",
                UserId = user.Id
            });
            if (countryId == null)
            {
                return NotFound();
            }
            Country = await _appVariableService.GetCountryById(countryId.Value);
            if (Country != null)
            {
                await _appVariableService.DeactivateCountryAsync(Country.ID, user.Id);
            }

            return RedirectToPage("./SystemData");
        }
    }
}
