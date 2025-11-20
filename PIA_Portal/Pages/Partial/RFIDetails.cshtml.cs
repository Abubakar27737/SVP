using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal
{
    [PermissionAuthorize("ViewRFIDetails")]
    public class RFIDetailsModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        protected readonly ILogger<RFIDetailsModel> _logger;
        private IAuditTrailService _auditTrailService;
        private IUserManagementService _userMgmtService;

        public RFIDetailsModel(IRFIDetailsService rfiDetailsService, ILogger<RFIDetailsModel> logger, IAuditTrailService auditTrailService,
            IUserManagementService userMgmtService)
        {
            _rfiDetailsService = rfiDetailsService;
            _auditTrailService = auditTrailService;
            _userMgmtService = userMgmtService;
            _logger = logger;
        }

        public RFIDetails RFIDetails { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rfid = await _rfiDetailsService.GetRFIDetailsAsync(id.Value);
            RFIDetails = await _rfiDetailsService.GetRFIDetailsByNXPNumberAsync(rfid.NxpNumber, false);
            
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Details Page",
                ActivityDetail = $"User attempted to view details of RFI form with id: {id}",
                UserId = user.Id
            });

            if (RFIDetails == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}