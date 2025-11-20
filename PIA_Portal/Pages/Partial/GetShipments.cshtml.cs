using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using PIA_Model.Services;
using PIA_Model.Models;
using PIA_Portal.Pages.Reports;

namespace PIA_Portal.Pages.Partial
{

    public class GetShipmentsModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        protected readonly ILogger<GetShipmentsModel> _logger;

        public List<Shipment> Shipments { get; set; }
        public string SType { get; set; }
        public string PrintType { get; set; }
        public RFIDetails RFIDetails { get; set; }

        public GetShipmentsModel(IRFIDetailsService rfiDetailsService, IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            ILogger<GetShipmentsModel> logger)
        {
            _rfiDetailsService = rfiDetailsService;
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGet(int rfiId, string sType, string print = null)
        {
            PrintType = !string.IsNullOrWhiteSpace(print) ? "print" : "";
            SType = sType;
            RFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(rfiId);
            if(sType == "cci")
                Shipments = RFIDetails.Shipments.Where(x => x.HasLeftWorkflow && x.IsApproved && x.IsActive).ToList();
            else if (sType == "pci")
                Shipments = RFIDetails.Shipments.Where(x => x.HasLeftInspection && x.IsActive).ToList();
            else if (sType == "nci")
                Shipments = RFIDetails.Shipments.Where(x => x.HasLeftWorkflow && x.IsRejected && x.IsActive).ToList();
            else if (sType == "details")
                Shipments = RFIDetails.Shipments.Where(x => x.IsActive).ToList();
            return Page();
        }
    }
}
