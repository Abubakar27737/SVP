using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using OpenHtmlToPdf;
using PIA_Model;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.EmailService;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages
{
    public class CCIModel : PageModel
    {
        private IRFIDetailsService _rfiDetailsService;
        private IShipmentService _shipmentService;
        private IInstitutionService _instService;
        private readonly ILogger<RFIDetailsModel> _logger;
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private IApplicationVariableService _avService;
        private IInspectionAttachmentService _iaService;
        private TRMSService _trmsService;
        private ITerminalService _terminalService;
        private AWSEmailSender _emailService;
        private readonly string _targetFilePath;

        public CCIModel(IRFIDetailsService rfiDetailsService, ILogger<RFIDetailsModel> logger, IUserManagementService userMgmtService,
            IInstitutionService instService, IAuditTrailService auditTrailService, IApplicationVariableService avService,
            IShipmentService shipmentService, TRMSService trmsService, ITerminalService terminalService, AWSEmailSender emailService,
            IConfiguration config, IInspectionAttachmentService iaService)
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
            _terminalService = terminalService;
            _emailService = emailService;
            _targetFilePath = config.GetValue<string>("StoredFilesPath");
            _iaService = iaService;
        }

        public RFIDetails RFIDetails { get; set; }
        [BindProperty] public int RFIDetailsId { get; set; }
        //[BindProperty] public DateTime ExpectedShippingDate { get; set; }
        public bool AutoGen { get; set; } = false;
        public bool AutoPrint { get; set; } = false;
        public string HSCode { get; set; }
        [BindProperty] public string CCINumber { get; set; }
        [BindProperty] public int ShipmentId { get; set; }
        public string CargoNames { get; set; }
        public Institution Institution { get; set; }
        public bool IsOilBasedPIA { get; set; }
        public List<IGrouping<DateTime?, PIA_Model.Models.Shipment>> GroupedShipments { get; set; }
        public List<PIA_Model.Models.Shipment> ExporterShipments { get; set; }
        public List<Container> Containers { get; set; } = new List<Container>();

        public async Task<IActionResult> OnGetAsync(int? id, /*DateTime? eDate,*/ string generate, int? rfiId = null)
        {
            //var user = await _userMgmtService.GetUserAsync(User);
            if (id == null/* || eDate == null*/)
            {
                return NotFound();
            }
            if (id == 0 && rfiId != null)
            {
                var rfiDetails = _rfiDetailsService.GetAll().Include(x => x.Shipments).AsNoTracking().FirstOrDefault(x => x.Id == rfiId);
                id = rfiDetails.Shipments.FirstOrDefault(x => !x.HasLeftWorkflow).Id;
            }
            ShipmentId = id.Value;
            var shipment = await _shipmentService.FetchShipmentById(id.Value);
            if (string.IsNullOrWhiteSpace(shipment.CCINumber))
            {
                shipment.CCINumber = await _rfiDetailsService.GenerateAndSaveCertificateNumber("cci", shipment.Id);
            }
            RFIDetails = await _rfiDetailsService.GetRFIDetailsAsync(shipment.RFIDetailsId.Value);
            if (RFIDetails?.Shipments != null)
            {
                foreach (var shipmentItem in RFIDetails.Shipments)
                {
                    shipmentItem.Cargos = shipmentItem.Cargos.Where(x => x.IsActive)?.ToList();
                }
            }
            RFIDetails.Shipments = new List<PIA_Model.Models.Shipment>().Append(shipment).ToArray();
            //RFIDetails.Shipments = RFIDetails.Shipments.Where(x => /*x.ExpectedShippingDate.Value == eDate &&*/ x.IsInspectionReport).ToList();
            //if(user.InstitutionCode != RFIDetails.InstitutionCode && !user.IsInternalUser) return NotFound();
            Institution = await _instService.FindInstitutionByIdAsync(RFIDetails.InstitutionCode);
            IsOilBasedPIA = Institution.InstitutionType.Name == "Oil-Based PIA";

            if (RFIDetails == null)
            {
                return NotFound();
            }

            ExporterShipments = (await _rfiDetailsService.GetRFIDetailsByNXPNumberAsync(RFIDetails.NxpNumber, false)).Shipments.ToList();
            RFIDetailsId = RFIDetails.Id; /*ExpectedShippingDate = eDate.Value;*/
            if (!string.IsNullOrWhiteSpace(generate))
            {
                if (generate.ToLower() == "yes")
                    AutoGen = true;
                if (generate.ToLower() == "print")
                    AutoPrint = true;
            }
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

            await ReplaceForeignIdsWithCorrspondingName();

            var containers = RFIDetails.Shipments.FirstOrDefault()?.Containers?.Where(x => x.IsActive);
            if (containers != null && containers.Any())
            {
                Containers.AddRange(containers);
            }
            //SetDistinctContainers();

            return Page();
        }

        [PermissionAuthorize("GenerateCCI")]
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to generate CCI with RFIid ==> {RFIDetailsId}",
                UserId = user.Id
            });
            var baseURL = (await _avService.GetByNameAsync("BASE_URL")).Value;

            // Create an HttpClientHandler that disables SSL certificate validation.
            HttpClientHandler handler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
            };

            using (HttpClient client = new HttpClient(handler))
            {
                var response = await client.GetAsync($"{baseURL}CCI?id={ShipmentId}&generate=yes");
                var htmlString = await response.Content.ReadAsStringAsync();
                var pdf = Pdf.From(htmlString).Content();
                var rfiDetails = _rfiDetailsService.GetAll().AsNoTracking().FirstOrDefault(x => x.Id == RFIDetailsId);
                IsOilBasedPIA = (await _instService.FindInstitutionByIdAsync(user.InstitutionCode)).InstitutionType.Name == "Oil-Based PIA";

                var fileName = $"CCI_{CCINumber}.pdf";
                if (!rfiDetails.HasCCIBeenGenerated && !IsOilBasedPIA)
                {
                    var result = await _trmsService.SearchUploadAndApproveOilAndNonOilShipmentCCI(ShipmentId, user.InstitutionCode, pdf, CCINumber);
                    if (string.IsNullOrWhiteSpace(result.ErrorMessage))
                    {
                        await SaveCCIFIleAsync(rfiDetails.NxpNumber, fileName, pdf, RFIDetailsId, ShipmentId, user.Id);
                    }
                }
                if (!rfiDetails.HasCCIBeenGenerated && IsOilBasedPIA)
                {
                    //send email to exporter with CCI attached
                    var contentType = new ContentType("application", "pdf");
                    await SendCCIToExporterAndPIAEmailAddressesAsync(_emailService, rfiDetails, user.Email, fileName, pdf, contentType);
                    await SaveCCIFIleAsync(rfiDetails.NxpNumber, fileName, pdf, RFIDetailsId, ShipmentId, user.Id);
                    await _rfiDetailsService.CloseRFIShipmentForOil(rfiDetails.Id, ShipmentId, user.Id);
                }
                return new FileContentResult(pdf, "application/pdf");
            }
        }

        private async Task SaveCCIFIleAsync(string nxpNumber, string cciFileName, byte[] fileData, int rfiId, int shpmtId, string userId)
        {
            try
            {
                var rfiFolder = $"NXP - {nxpNumber}";
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), _targetFilePath, rfiFolder);
                var filePath = Path.Combine(folderPath, cciFileName);
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                // Write the byte array to the file
                System.IO.File.WriteAllBytes(filePath, fileData);
                var subject = "CCI Generated!";
                var message = $"CCI for NXP: {nxpNumber} with file name {cciFileName} has been generated.";
                await _iaService.AddFileAttachmentAsync(new InspectionAttachment
                {
                    Name = cciFileName,
                    rfiDetailsId = rfiId,
                    ShipmentId = shpmtId,
                    FileLocation = filePath
                }, userId, subject, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while saving the file: " + ex.Message);
            }
        }

        private async Task SendCCIToExporterAndPIAEmailAddressesAsync(AWSEmailSender emailService, RFIDetails rfiDetails, string loggedInUserEmailAddress, string cciFileName, byte[] fileData, ContentType contentType)
        {
            var destinationEmailAddresses = new List<string> { rfiDetails.ExporterEmailAddress, loggedInUserEmailAddress };
            //var destinationEmailAddresses = new List<string> { "oseobaigbona@gmail.com", "joobaigbona@cbn.gov.ng" };
            var subject = $"CCI Generated for NXP {rfiDetails.NxpNumber}";
            var bodyText = $"Dear {rfiDetails.ExporterName},<br/> <p> This is to notify you that your designated PIA has concluded its verification and generated your CCI.</p> <p>Kindly find attached your Certificate of Clean Inspection</p><br />";
            var attachments = new List<EmailAttachment>
            {
                new EmailAttachment
                {
                    FileName = cciFileName,
                    Data = fileData,
                    ContentType = contentType
                }
            };
            await emailService.SendEmailAsync(destinationEmailAddresses, subject, bodyText, attachments);
        }

        private async Task ReplaceForeignIdsWithCorrspondingName()
        {
            int dpoint;
            bool isNumeric = int.TryParse(RFIDetails.Shipments.ElementAt(0).DischargePoint, out dpoint);
            if (isNumeric)
            {
                var sdpoint = (await _terminalService.GetAll().FirstOrDefaultAsync(x => x.Id == dpoint))?.Name;
                RFIDetails.Shipments.ElementAt(0).DischargePoint = string.IsNullOrWhiteSpace(sdpoint) ? RFIDetails.Shipments.ElementAt(0).DischargePoint : sdpoint;
            }

            int dport;
            isNumeric = int.TryParse(RFIDetails.Shipments.ElementAt(0).DestinationPort, out dport);
            if (isNumeric)
            {
                var sdport = (await _terminalService.GetAll().FirstOrDefaultAsync(x => x.Id == dport))?.Name;
                RFIDetails.Shipments.ElementAt(0).DestinationPort = string.IsNullOrWhiteSpace(sdport) ? RFIDetails.Shipments.ElementAt(0).DestinationPort : sdport;
            }

            int country;
            isNumeric = int.TryParse(RFIDetails.Shipments.ElementAt(0).Country, out country);
            if (isNumeric)
            {
                var scountry = (await _shipmentService.FetchAllCountries().FirstOrDefaultAsync(x => x.ID == country))?.Name;
                RFIDetails.Shipments.ElementAt(0).Country = string.IsNullOrWhiteSpace(scountry) ? RFIDetails.Shipments.ElementAt(0).Country : scountry;
            }
        }

        private void SetDistinctContainers()
        {
            if (RFIDetails.Shipments.FirstOrDefault()?.Containers != null)
            {
                foreach (var container in RFIDetails.Shipments.FirstOrDefault().Containers)
                {
                    if (!Containers.Any(x => x.Number == container.Number && x.ContainerTypeID == container.ContainerTypeID))
                    {
                        Containers.Add(container);
                    }
                }
            }
        }
    }
}