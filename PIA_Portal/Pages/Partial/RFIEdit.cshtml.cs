using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal
{
    public class RFIEditModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IAuditTrailService _auditTrailService;
        private ITerminalService _portService;
        private IUserManagementService _userMgmtService;
        private TRMSService _trmsService;
        protected readonly ILogger<RFIEditModel> _logger;

        public RFIEditModel(IRFIDetailsService rfiDetailsService, IAuditTrailService auditTrailService, ITerminalService portService,
            IUserManagementService userMgmtService, ILogger<RFIEditModel> logger, TRMSService trmsService)
        {
            _rfiDetailsService = rfiDetailsService;
            _auditTrailService = auditTrailService;
            _userMgmtService = userMgmtService;
            _portService = portService;
            _logger = logger;
            _trmsService = trmsService;
        }

        public RFIDetails RFIDetails { get; set; }

        [PermissionAuthorize("RegisterRFIDetails")]
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            ViewData["Ports"] = new SelectList(_portService.GetAll(), "Id", "Name");
            if (id == null)
            {
                return Page();
            }

            RFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(id.Value);
            if (RFIDetails == null)
            {
                return NotFound();
            }
            return Page();
        }

        [PermissionAuthorize("FetchNXPDetails")]
        public async Task<IActionResult> OnGetNXPFormDetailsAsync(string nxpNumber)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "RFI Edit Page",
                ActivityDetail = $"User attempted to fetch nxp form details with nxp number: {nxpNumber}",
                UserId = user.Id
            });
            try
            {
                if(_rfiDetailsService.DoesNXPFormHaveShipmentInWorkflow(nxpNumber))
                    return BadRequest("This NXP has a shipment still pending in the workflow, kindly complete it before creating new shipment on the system.");
                //if((await _rfiDetailsService.GetRFIDetailsByNXPNumberAsync(nxpNumber)) != null)
                //    return BadRequest("NXP number already exist on the system.");

                var result= await _trmsService.FetchAndConvertFormNXPDetailsFromTRMSAsync(nxpNumber, user.InstitutionCode);
                RFIDetails = result.RFIDetails;//await _trmsService.FetchAndConvertFormNXPDetailsFromTRMSAsync(nxpNumber, user.InstitutionCode);
                //if(RFIDetails.InstitutionCode != user.InstitutionCode)
                //    return BadRequest("This NXP is not registered with your institution");
                if (RFIDetails != null){
                    RFIDetails.NxpNumber = nxpNumber;
                    return new JsonResult(RFIDetails);
                }else{
                    return BadRequest("NXP number does not exist"+result.errormessage??"");
                }
            }catch(Exception ex){
                return BadRequest(ex.Message);
            }
        }
    }
}