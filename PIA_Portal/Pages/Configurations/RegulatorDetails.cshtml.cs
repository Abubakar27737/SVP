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
    public class RegulatorDetailsModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        private IRegulatorService _regulatorService;

        public RegulatorDetailsModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService, IRegulatorService regulatorService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _regulatorService = regulatorService;
        }

        public Regulator Regulator { get; set; }
        public bool DeletePage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? regulatorId, string deletePage)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to view port details with id ==>{regulatorId}",
                UserId = user.Id
            });
            if (regulatorId == null)
            {
                return NotFound();
            }
            if (!String.IsNullOrEmpty(deletePage))
            {
                this.DeletePage = true;
            }
            Regulator = await _regulatorService.GetById(regulatorId.Value);

            if (Regulator == null)
            {
                return NotFound();
            }
            return Page();
        }

        [PermissionAuthorize("DeactivateRegulator")]
        public async Task<IActionResult> OnPostAsync(int? regulatorId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to view regulator details with id ==>{regulatorId}",
                UserId = user.Id
            });
            if (regulatorId == null)
            {
                return NotFound();
            }
            Regulator = await _regulatorService.GetById(regulatorId.Value);
            if (Regulator != null)
            {
                await _regulatorService.DeactivateAsync(Regulator, user.Id);
            }

            return RedirectToPage("./SystemData");
        }
    }
}