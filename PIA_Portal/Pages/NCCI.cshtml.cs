using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using OpenHtmlToPdf;
using Org.BouncyCastle.Asn1.X509;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages
{

    public class NCCIModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IShipmentService _shipmentService;
        private IInstitutionService _instService;
        private readonly ILogger<RFIDetailsModel> _logger;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IApplicationVariableService _avService;
        private TRMSService _trmsService;

        public NCCIModel(IRFIDetailsService rfiDetailsService, ILogger<RFIDetailsModel> logger, IUserManagementService userMgmtService,
            IInstitutionService instService, IAuditTrailService auditTrailService, IApplicationVariableService avService,
            IShipmentService shipmentService, TRMSService trmsService)
        {
            _rfiDetailsService = rfiDetailsService;
            _shipmentService = shipmentService;
            _logger = logger;
            _userMgmtService = userMgmtService;
            _instService = instService;
            _auditTrailService = auditTrailService;
            _avService = avService;
            AutoGen = false;
            _trmsService = trmsService;
        }
        public RFIDetails RFIDetails { get; set; }
        [BindProperty] public int RFIDetailsId { get; set; }
        //[BindProperty] public DateTime ExpectedShippingDate { get; set; }
        public bool AutoGen { get; set; }
        public string HSCode { get; set; }
        [BindProperty] public string NCCINumber { get; set; }
        [BindProperty] public int ShipmentId { get; set; }
        public string CargoNames { get; set; }
        public Institution Institution { get; set; }
        public bool IsOilBasedPIA { get; set; }
        public List<IGrouping<DateTime?, PIA_Model.Models.Shipment>> GroupedShipments { get; set; }
        public List<Shipment> ExporterShipments { get; set; }
        public List<Container> Containers { get; set; } = new List<Container>();


        public async Task<IActionResult> OnGetAsync(int? id, /*DateTime? eDate,*/ string generate)
        {
            //var user = await _userMgmtService.GetUserAsync(User);
            if (id == null/* || eDate == null*/)
            {
                return NotFound();
            }
            ShipmentId = id.Value;
            var shipment = await _shipmentService.FetchShipmentById(id.Value);
            if (string.IsNullOrWhiteSpace(shipment.NCCINumber))
            {
                await _rfiDetailsService.GenerateAndSaveCertificateNumber("ncci", shipment.Id);
            }
            RFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(shipment.RFIDetailsId.Value);
            if (RFIDetails?.Shipments != null)
            {
                foreach (var shipmentItem in RFIDetails.Shipments)
                {
                    shipmentItem.Cargos = shipmentItem.Cargos.Where(x => x.IsActive)?.ToList();
                }
            }
            RFIDetails.Shipments = new List<Shipment>().Append(shipment).ToArray();

            Institution = await _instService.FindInstitutionByIdAsync(RFIDetails.InstitutionCode);
            IsOilBasedPIA = Institution.InstitutionType.Name == "Oil-Based PIA";

            if (RFIDetails == null)
            {
                return NotFound();
            }

            ExporterShipments = (await _rfiDetailsService.GetRFIDetailsByNXPNumberAsync(RFIDetails.NxpNumber, false)).Shipments.ToList();
            RFIDetailsId = id.Value; /*ExpectedShippingDate = eDate.Value;*/
            if (!string.IsNullOrWhiteSpace(generate) && generate.ToLower() == "yes")
                AutoGen = true;
            GroupedShipments = RFIDetails.Shipments.Where(x => x.IsInspectionReport).GroupBy(x => x.ExpectedShippingDate).ToList();
            StringBuilder sb_hscode = new StringBuilder();
            StringBuilder sb_cargoName = new StringBuilder();
            List<string> allHSCodes = new List<string>();
            List<string> allCargoNames = new List<string>();
            foreach (var item in RFIDetails.Shipments)
            {
                var hscodes = item.Cargos.Select(x => x.HSCode).ToList();
                var cargoNames = item.Cargos.Select(x => x.Name).ToList();
                foreach (var hscode in hscodes)
                {
                    allHSCodes.Add(hscode);
                }
                foreach (var cargoName in cargoNames)
                {
                    allCargoNames.Add(cargoName);
                }
            }
            allHSCodes = allHSCodes.Distinct().ToList();
            allCargoNames = allCargoNames.Distinct().ToList();
            foreach (var item in allHSCodes)
            {
                sb_hscode.Append($"{item}; ");
            }
            foreach (var item in allCargoNames)
            {
                sb_cargoName.Append($"{item}; ");
            }
            HSCode = sb_hscode.ToString();
            CargoNames = sb_cargoName.ToString();

            var containers = RFIDetails.Shipments.FirstOrDefault()?.Containers?.Where(x => x.IsActive);
            if (containers != null && containers.Any())
            {
                Containers.AddRange(containers);
            }

            return Page();
        }

        [PermissionAuthorize("GenerateCCI")]
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to generate NCCI with RFIid ==> {RFIDetailsId}",
                UserId = user.Id
            });
            var baseURL = (await _avService.GetByNameAsync("BASE_URL")).Value;
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync($"{baseURL}NCCI?id={RFIDetailsId}&eDate=ExpectedShippingDate&generate=yes");
                var htmlString = await response.Content.ReadAsStringAsync();
                var pdf = Pdf.From(htmlString).Content();
                var result = await _trmsService.SearchAndRejectNonOilShipmentCCI(ShipmentId, user.InstitutionCode);
                return new FileContentResult(pdf, "application/pdf");
            }
        }
    }
}
