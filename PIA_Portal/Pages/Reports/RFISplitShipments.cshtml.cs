using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PIA_Model.Models;
using PIA_Model.Services;

namespace PIA_Portal.Pages.Reports
{
    public class RFISplitShipmentsModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IAuthorizationService _authorizationService;
        protected readonly ILogger<RFISplitShipmentsModel> _logger;

        public RFIDetails RFIDetails { get; set; }
        public List<IGrouping<DateTime?, Shipment>> GroupedShipments { get; set; }

        public RFISplitShipmentsModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            ILogger<RFISplitShipmentsModel> logger, IAuthorizationService authorizationService)
        {
            _rfiDetailsService = rfiDetailsService;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _authorizationService = authorizationService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return Page();
            }
            var user = await _userMgmtService.GetUserAsync(User);
            
            RFIDetails = await _rfiDetailsService.GetRFIDetailsWithInspectionShipmentsDetailsInLoggedInInstitutionAsync(id.Value, user.InstitutionCode);

            GroupedShipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport).GroupBy(x => x.ExpectedShippingDate).ToList();
            //RFIDetails.Shipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport).GroupBy(x => x.ExpectedShippingDate).ToList();
            if (RFIDetails == null)
            {
                return NotFound();
            }
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Edit Inspection Page",
                ActivityDetail = $"User attempted to view Split Shipments page of RFI with ID: {id}",
                UserId = user.Id
            });
            return Page();
        }
    }
}
