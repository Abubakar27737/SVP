using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PIA_Model.Models;
using PIA_Model.Services;

namespace PIA_Portal.Pages.Tasks
{
    public class CompleteRegistrationModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IShipmentService _shipmentService;
        private IAuditTrailService _auditTrailService;
        private readonly IEmailSender _emailSender;
        private ITerminalService _portService;
        private IUserManagementService _userMgmtService;
        protected readonly ILogger<CompleteRegistrationModel> _logger;

        public CompleteRegistrationModel(IRFIDetailsService rfiDetailsService, IEmailSender emailSender, IAuditTrailService auditTrailService,
            ITerminalService portService, IUserManagementService userMgmtService, ILogger<CompleteRegistrationModel> logger, IShipmentService shipmentService)
        {
            _rfiDetailsService = rfiDetailsService;
            _emailSender = emailSender;
            _auditTrailService = auditTrailService;
            _userMgmtService = userMgmtService;
            _portService = portService;
            _logger = logger;
            _shipmentService = shipmentService;
        }

        [BindProperty]
        public RFIDetails RFIDetails { get; set; }

        public async Task<IActionResult> OnGetAsync(string code = null)
        {
            if (code == null)
            {
                return BadRequest("A valid code must be supplied to complete registration.");
            }
            else
            {
                (bool isTokenConfirmed, string rfiNumber) = _rfiDetailsService.ConfirmRFIRegistrationToken(code);
                if (!isTokenConfirmed)
                {
                    return BadRequest("A valid code must be supplied to complete registration.");
                }
                RFIDetails = await _rfiDetailsService.GetRFIDetailsByRFINumber(rfiNumber, false);
                RFIDetails.SplitShipmentDetails = new List<SplitShipmentDetails>();
                foreach (var item in RFIDetails?.Shipments?.FirstOrDefault().Cargos)
                {
                    RFIDetails.SplitShipmentDetails.Add(new SplitShipmentDetails
                    {
                        SplitShipmentItemId = item.SplitShipmentItemId,
                        SplitShipmentDescription = item.HSCode + " - " + item.Description
                    });
                }
                var nigeranPorts = _portService.GetAll().Include(x => x.Country).Where(x => x.Country.Name.ToLower() == "nigeria");
                ViewData["Ports"] = new SelectList(_portService.GetAll(), "Id", "Name");
                ViewData["NigerianPorts"] = new SelectList(nigeranPorts, "Id", "Name");
                return Page();
            }
        }

        public JsonResult OnGetSearch(string term)
        {
            var results = _portService.GetAll()
                .Where(s => s.Name.Contains(term) || s.Name.Length < term.Length)
                .Select(s => new { id = s.Id, text = s.Name })
                .ToList();

            return new JsonResult(results);
        }

        public async Task<IActionResult> OnGetPrintRFIDetailsAsync(int rfiID)
        {
            RFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(rfiID);
            ViewData["Ports"] = new SelectList(_portService.GetAll(), "Id", "Name");
            RFIDetails.HasCompletedRFIFormRegistration = false;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var rfiDetails = await _rfiDetailsService.GetRFIDetailsByRFINumber(RFIDetails.RFINumber, false);
                    var rfiDetails_IR = await _rfiDetailsService.GetRFIDetailsByRFINumber(RFIDetails.RFINumber, true);
                    if (rfiDetails.HasCompletedRFIFormRegistration || rfiDetails_IR.HasCompletedRFIFormRegistration)
                        return new JsonResult("This RFI Form Registration is already Completed. Contact your PIA if you still wish to amend your registration details.");
                    rfiDetails.ExporterName = rfiDetails_IR.ExporterName = RFIDetails.ExporterName;
                    rfiDetails.ExporterAddress = rfiDetails_IR.ExporterAddress = RFIDetails.ExporterAddress;
                    rfiDetails.ConsigneeName = rfiDetails_IR.ConsigneeName = RFIDetails.ConsigneeName;
                    rfiDetails.ConsigneeAddress = rfiDetails_IR.ConsigneeAddress = RFIDetails.ConsigneeAddress;
                    rfiDetails.ExportTerminal = rfiDetails_IR.ExportTerminal = RFIDetails.ExportTerminal;
                    rfiDetails.VesselIMONumber = rfiDetails_IR.VesselIMONumber = RFIDetails.VesselIMONumber;
                    rfiDetails.VesselName = rfiDetails_IR.VesselName = RFIDetails.VesselName;
                    rfiDetails.LoadingReferenceNumber = rfiDetails_IR.LoadingReferenceNumber = RFIDetails.LoadingReferenceNumber;
                    rfiDetails.ShippingAgent = rfiDetails_IR.ShippingAgent = RFIDetails.ShippingAgent;
                    rfiDetails.TotalFOBExporter = rfiDetails_IR.TotalFOBExporter = RFIDetails.TotalFOBExporter;
                    rfiDetails.ShippingDate = rfiDetails_IR.ShippingDate = RFIDetails.ShippingDate;
                    rfiDetails.RegistryPort = rfiDetails_IR.RegistryPort = RFIDetails.RegistryPort;
                    rfiDetails.DischargePoint = rfiDetails_IR.DischargePoint = RFIDetails.DischargePoint;
                    rfiDetails.PreLiftingMeetingDate = rfiDetails_IR.PreLiftingMeetingDate = RFIDetails.PreLiftingMeetingDate;
                    rfiDetails.GrossWeight = rfiDetails_IR.GrossWeight = RFIDetails.GrossWeight;
                    rfiDetails.NetWeight = rfiDetails_IR.NetWeight = RFIDetails.NetWeight;
                    rfiDetails.HasCompletedRFIFormRegistration = rfiDetails_IR.HasCompletedRFIFormRegistration = true;
                    RFIDetails.TaskStatus = string.Empty;
                    rfiDetails_IR.TaskStatus = string.IsNullOrWhiteSpace(rfiDetails_IR.AssignedPIAUserId) ? WorkflowStatus.NEW.ToString() : WorkflowStatus.PENDING.ToString();
                    await _rfiDetailsService.UpdateRFIDetailsAsync(rfiDetails);
                    await _rfiDetailsService.UpdateRFIDetailsAsync(rfiDetails_IR);
                    //todo update inspection report shipment
                    var shipment = rfiDetails_IR.Shipments.Where(x => x.IsInspectionReport && x.IsActive && !x.HasLeftWorkflow).FirstOrDefault();
                    var cargos = new List<Cargo>();
                    var ssDets = RFIDetails.SplitShipmentDetails.Where(x => x.IsChecked);
                    shipment.ToTalFOB = 0.00m;
                    shipment.GrossWeight = 0.00m;
                    shipment.NetWeight = 0.00m;
                    shipment.TotalQuantity = ssDets.Sum(x => x.SplitShipmentQuantity).GetValueOrDefault();
                    foreach (var item in ssDets)
                    {
                        var existingCargo = shipment.Cargos.FirstOrDefault(x => x.SplitShipmentItemId == item.SplitShipmentItemId);
                        var newCargo = new Cargo()
                        {
                            ShipmentCode = existingCargo.ShipmentCode,
                            SplitShipmentItemId = existingCargo.SplitShipmentItemId,
                            Name = existingCargo.Name,
                            HSCode = existingCargo.HSCode,
                            Description = existingCargo.Description,
                            Quantity = item.SplitShipmentQuantity,
                            UnitPrice = 0,
                            MeasurementUnit = existingCargo.MeasurementUnit,
                            Quality = existingCargo.Quality,
                            GrossWeight = 0.00m,
                            NetWeight = 0.00m,
                        };
                        cargos.Add(newCargo);
                    }
                    //shipment.Cargos = cargos;
                    await _shipmentService.AddShipmentAsync(shipment, /*user.Id,*/ cargos);

                    await _emailSender.SendEmailAsync(
                                rfiDetails.RegisteredBy.Email,
                                $"REGISTRATION FORM COMPLETED ON RFI FORM - {rfiDetails.NxpNumber}",
                                $"Dear {rfiDetails_IR.RegisteredBy.Name}, <p> This is notify you that {rfiDetails_IR.ExporterName} has completed his RFI from with number: {rfiDetails_IR.RFINumber}.</p> <p>Thank you.</p>");
                    return new JsonResult("Success");
                }
                catch (Exception ex)
                {
                    return new BadRequestObjectResult(ex);
                }
            }
            return new JsonResult("An error occurred");
        }
    }
}
