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
    public class PortDetailsModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        private ITerminalService _portService;

        public PortDetailsModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService, ITerminalService portService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _portService = portService;
        }

        public Terminal Port { get; set; }
        public bool DeletePage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? portId, string deletePage)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to view port details with id ==>{portId}",
                UserId = user.Id
            });
            if (portId == null)
            {
                return NotFound();
            }
            if (!String.IsNullOrEmpty(deletePage))
            {
                this.DeletePage = true;
            }
            Port = await _portService.GetById(portId.Value);

            if (Port == null)
            {
                return NotFound();
            }
            return Page();
        }

        [PermissionAuthorize("DeactivatePort")]
        public async Task<IActionResult> OnPostAsync(int? portId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to deactivate port with id ==>{portId}",
                UserId = user.Id
            });
            if (portId == null)
            {
                return NotFound();
            }
            Port = await _portService.GetById(portId.Value);
            if (Port != null)
            {
                await _portService.DeactivateAsync(Port, user.Id);
            }

            return RedirectToPage("./SystemData");
        }
    }
}