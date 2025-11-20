using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Cmp;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public class RFIDetailsService : IRFIDetailsService
    {
        private IRFIDetailsRepo _rfiDetailsRepo;
        private IWorkflowCommunicationRepo _wfCommRepo;
        private IShipmentRepo _shipmentRepo;
        private ICargoRepo _cargoRepo;
        private IInstitutionRepo _instRepo;
        private readonly UserManager<PIAUser> _userManager;
        private IApplicationVariableRepo _appVariableRepo;
        private IContainerRepo _conatinerRepo;
        private TRMSService _trmsService;
        private IConfiguration _config;

        const string _salt = "5g10MefjCB-_s3zSDWyp";
        const string _alg = "HmacSHA512";

        public RFIDetailsService(IRFIDetailsRepo rfiDetailsRepo, IWorkflowCommunicationRepo wfCommRepo, IShipmentRepo shipmentRepo,
            IInstitutionRepo instRepo, IApplicationVariableRepo appVariableRepo, IConfiguration config, UserManager<PIAUser> userManager,
            TRMSService trmsService, ICargoRepo cargoRepo, IContainerRepo conatinerRepo)
        {
            _config = config;
            _userManager = userManager;
            _rfiDetailsRepo = rfiDetailsRepo;
            _shipmentRepo = shipmentRepo;
            _wfCommRepo = wfCommRepo;
            _appVariableRepo = appVariableRepo;
            _instRepo = instRepo;
            _trmsService = trmsService;
            _cargoRepo = cargoRepo;
            _conatinerRepo = conatinerRepo;
        }

        public bool DoesItemExist(int id) => _rfiDetailsRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _rfiDetailsRepo.GetAll().Any(item => item.Id.ToString() == id);

        public int GetTotalNoOfApprovedRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis) { 
            switch (dashboardOverviewPermissionStatus)
            {
                case "CBNOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.APPROVED.ToString() && item.IsInspectionReport && item.IsActive).Count();
                case "InstitutionOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.APPROVED.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && item.IsActive).Count();
                default:
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.APPROVED.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && rfis.Contains(item.Id) && item.IsActive).Count();
            }
        }

        public int GetTotalNoOfPendingRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis) {
            switch (dashboardOverviewPermissionStatus)
            {
                case "CBNOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus != WorkflowStatus.APPROVED.ToString() && item.TaskStatus != WorkflowStatus.REJECTED.ToString() && item.IsInspectionReport && item.IsActive).Count();
                case "InstitutionOverview":                                                                                
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus != WorkflowStatus.APPROVED.ToString() && item.TaskStatus != WorkflowStatus.REJECTED.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && item.IsActive).Count();
                default:                                                                                                   
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus != WorkflowStatus.APPROVED.ToString() && item.TaskStatus != WorkflowStatus.REJECTED.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && rfis.Contains(item.Id) && item.IsActive).Count();
            }
        }

        public int GetTotalNoOfRejectedRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis) {
            switch (dashboardOverviewPermissionStatus)
            {
                case "CBNOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.REJECTED.ToString() && item.IsInspectionReport && item.IsActive).Count();
                case "InstitutionOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.REJECTED.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && item.IsActive).Count();
                default:
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.REJECTED.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && rfis.Contains(item.Id) && item.IsActive).Count();
            }
        }

        public int GetTotalNoOfUnAssignedRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis) {
            switch (dashboardOverviewPermissionStatus)
            {
                case "CBNOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.NEW.ToString() && item.IsInspectionReport && item.IsActive).Count();
                case "InstitutionOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.NEW.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && item.IsActive).Count();
                default:
                    return _rfiDetailsRepo.GetAll().Where(item => item.TaskStatus == WorkflowStatus.NEW.ToString() && item.IsInspectionReport && item.InstitutionCode == user.InstitutionCode && rfis.Contains(item.Id) && item.IsActive).Count();
            }
        }

        public int GetTotalNoOfRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis) {
            switch (dashboardOverviewPermissionStatus)
            {
                case "CBNOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.IsActive && item.IsInspectionReport).Count();
                case "InstitutionOverview":
                    return _rfiDetailsRepo.GetAll().Where(item => item.InstitutionCode == user.InstitutionCode && item.IsActive && item.IsInspectionReport).Count();
                default:
                    return _rfiDetailsRepo.GetAll().Where(item => item.InstitutionCode == user.InstitutionCode && rfis.Contains(item.Id) && item.IsActive && item.IsInspectionReport).Count();
            }
        }

        public async Task<string> GetFolderNameAsync(int id) {
            var rfiFolder = "NXP - " + (await _rfiDetailsRepo.GetAll().FirstOrDefaultAsync(x => x.Id == id)).NxpNumber;
            return rfiFolder;
        }

        public async Task<List<IGrouping<int, RFIDetails>>> GroupRFIDetailsByStatusAndMonthAsync(string taskStatus, string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis)
        {
            var allowableYears = new List<int>{ DateTime.Now.Year - 1, DateTime.Now.Year };
            switch (dashboardOverviewPermissionStatus)
            {
                case "CBNOverview":
                    return (await GetAll().Where(x => x.TaskStatus == taskStatus && x.IsInspectionReport && x.IsActive && allowableYears.Contains(x.CreatedDate.Value.Year))?.GroupBy(x => x.CreatedDate.Value.Month)?.ToListAsync());
                case "InstitutionOverview":
                    return (await GetAll().Where(x => x.TaskStatus == taskStatus && x.IsInspectionReport && x.InstitutionCode == user.InstitutionCode && x.IsActive && allowableYears.Contains(x.CreatedDate.Value.Year))?.GroupBy(x => x.CreatedDate.Value.Month)?.ToListAsync());
                default:
                    return (await GetAll().Where(x => x.TaskStatus == taskStatus && x.IsInspectionReport && x.InstitutionCode == user.InstitutionCode && rfis.Contains(x.Id) && x.IsActive && allowableYears.Contains(x.CreatedDate.Value.Year))?.GroupBy(x => x.CreatedDate.Value.Month)?.ToListAsync());
            }
        }

        public async Task<RFIDetails> AddRFIDetailsAsync(RFIDetails rfiDetails)
        {
            //rfiDetails.RFINumber = (rfiDetails.IsInspectionReport) ? await GenerateRFINumberAsync(rfiDetails.InstitutionCode) : (await _rfiDetailsRepo.GetAll().FirstOrDefaultAsync(x => x.NXPNumber == rfiDetails.NXPNumber))?.RFINumber;
            rfiDetails.RFINumber = string.IsNullOrWhiteSpace(rfiDetails.RFINumber)? await GenerateRFINumberAsync(rfiDetails.InstitutionCode) : rfiDetails.RFINumber;
            rfiDetails.CreatedDate = DateTime.Now;
            var existingRFIs = _rfiDetailsRepo.GetAll().Where(x => x.NxpNumber == rfiDetails.NxpNumber).Include(x => x.Shipments);
            if (existingRFIs != null)
            {
                if(existingRFIs.SelectMany(x => x.Shipments).Any(x => x.IsInspectionReport && !x.HasLeftWorkflow))
                    return null;
            }
            //if (_rfiDetailsRepo.GetAll().Any(x => x.NXPNumber == rfiDetails.NXPNumber && x.IsInspectionReport == rfiDetails.IsInspectionReport)){
            //    return null;
            //}
            if (rfiDetails.IsInspectionReport && rfiDetails.Shipments != null)
            {
                //Calculate and update FOB value
                rfiDetails.TotalFOBExporter = 0;
                foreach (var item in rfiDetails.Shipments)
                {
                    rfiDetails.TotalFOBExporter += item.Cargos.Select(x => x.Quantity * x.UnitPrice).Sum();
                }
            }
            return await _rfiDetailsRepo.Insert(rfiDetails);            
        }

        public bool DoesNXPFormHaveShipmentInWorkflow(string nxpApplicationNumber)
        {
            var existingRFIs = _rfiDetailsRepo.GetAll().Where(x => x.NxpNumber == nxpApplicationNumber).Include(x => x.Shipments);
            if (existingRFIs != null)
            {
                if (existingRFIs.SelectMany(x => x.Shipments).Any(x => x.IsInspectionReport || !x.HasLeftWorkflow))
                    return true;
            }
            return false;
        }

        private async Task<string> GenerateRFINumberAsync(string piaCode)
        {
            var pia = await _instRepo.Find(piaCode);
            pia.LastRFINumber = pia.LastRFINumber.HasValue? ++pia.LastRFINumber : 1;
            await _instRepo.Update(pia);
            return $"SVP/{pia.ShortName}/{DateTime.Now.Year}/{pia.LastRFINumber:000000}";
        }

        public async Task<string> GenerateAndSaveCertificateNumber(string certType, int shipmentId)
        {
            var shipment = await _shipmentRepo.Find(shipmentId);
            string generatedNumber = "";
            switch(certType)
            {
                case "cci":
                    if (string.IsNullOrWhiteSpace(shipment.CCINumber))
                    { 
                        var appVar = _appVariableRepo.GetAll().FirstOrDefault(x => x.VariableName == "CCI_LAST_VALUE");
                        int cci = Convert.ToInt32(appVar?.Value); 
                        appVar.Value = (++cci).ToString();
                        generatedNumber = shipment.CCINumber = $"FGN_CCI_{cci:000000}";
                        await _appVariableRepo.Update(appVar);
                    }
                    break;
                case "pci":
                    if (string.IsNullOrWhiteSpace(shipment.PCINumber))
                    {
                        var appVar1 = _appVariableRepo.GetAll().FirstOrDefault(x => x.VariableName == "PCI_LAST_VALUE");
                        int pci = Convert.ToInt32(appVar1?.Value);
                        appVar1.Value = (++pci).ToString();
                        generatedNumber = shipment.PCINumber = $"FGN_PCI_{pci:000000}";
                        await _appVariableRepo.Update(appVar1);
                    }
                    break;
                case "ncci":
                    if (string.IsNullOrWhiteSpace(shipment.NCCINumber))
                    {
                        var appVar2 = _appVariableRepo.GetAll().FirstOrDefault(x => x.VariableName == "NCCI_LAST_VALUE");
                        int ncci = Convert.ToInt32(appVar2?.Value);
                        appVar2.Value = (++ncci).ToString();
                        generatedNumber = shipment.NCCINumber = $"FGN_NCCI_{ncci:000000}";
                        await _appVariableRepo.Update(appVar2);
                    }
                    break;
            }
            await _shipmentRepo.Update(shipment);
            return generatedNumber;
        }

        public string GenerateUniqueRFIRegistrationToken(string RFINumber)
        {
            string hash = GenerateBaseToken(RFINumber);
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Join(":", hash, RFINumber)));
        }

        public async Task<RFIDetails> GetRFIDetailsByRFINumber(string rfiNumber, bool isInspectionReport)
        {
            return (await _rfiDetailsRepo.GetAll().Include(x => x.Institution).Include(x => x.RegisteredBy).Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.RFINumber == rfiNumber && x.IsInspectionReport == isInspectionReport));
        }

        public async Task CloseRFIShipmentForOil(int rfiDetailId, int shipmentId, string loggedInUser)
        {
            var rfiDetails = await _rfiDetailsRepo.GetAll().FirstOrDefaultAsync(x => x.Id == rfiDetailId);
            var shipment= await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == shipmentId);
            shipment.IsApproved = true;
            shipment.HasLeftWorkflow = true;
            shipment.ModifiedDate = DateTime.Now;
            shipment.ModifiedBy = loggedInUser;
            rfiDetails.HasCCIBeenGenerated = true;
            rfiDetails.AssignedPIAUserId = null;
            rfiDetails.TaskStatus = nameof(WorkflowStatus.APPROVED);
            rfiDetails.ModifiedDate = DateTime.Now;
            rfiDetails.ModifiedBy = loggedInUser;
            await _shipmentRepo.Update(shipment);
            await _rfiDetailsRepo.Update(rfiDetails);
        }

        public (bool isHashCorrect, string rfiNumber) ConfirmRFIRegistrationToken(string registrationToken)
        {
            var tokenString = Encoding.UTF8.GetString(Convert.FromBase64String(registrationToken));
            var tokenParts = tokenString.Split(new char[] { ':' });
            var RFINumber = tokenParts[tokenParts.Length - 1];
            var hash = tokenParts[tokenParts.Length - 2];
            return (hash == GenerateBaseToken(RFINumber), RFINumber);
        }

        private string GenerateBaseToken(string RFINumber)
        {
            var rfi = _rfiDetailsRepo.GetAll().FirstOrDefault(x => x.RFINumber == RFINumber);
            string dataToBeEncrypted = rfi.ConsigneeEmailAddress + rfi.RFINumber + _salt;
            using (HMAC hmac = HMACSHA512.Create(_alg))
            {
                hmac.Key = Encoding.UTF8.GetBytes(_salt);
                hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToBeEncrypted));
                return Convert.ToBase64String(hmac.Hash);
            }
        }

        public async Task<RFIDetails> GetRFIDetailsAsync(int id) => await GetAll().Include(x => x.AssignedPIAUser).Include(x => x.AssignedByPIAUser).Include(x => x.Institution).Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == id);

        public async Task<RFIDetails> GetRFIDetailsByNXPNumberAsync(string nxpNumber, bool isInspectionReport = true) => await GetAll().Include(x => x.AssignedPIAUser).Include(x => x.AssignedByPIAUser).Include(x => x.Shipments).ThenInclude(x => x.Cargos).OrderByDescending(x => x.CreatedDate).FirstOrDefaultAsync(x => x.NxpNumber == nxpNumber && x.IsActive && x.IsInspectionReport == isInspectionReport);

        public async Task<RFIDetails> GetRFIDetailsWithInspectionShipmentsDetailsInLoggedInInstitutionAsync(int id, string userInstitution) { 
            var rfidets = await GetAll().Include(x => x.Shipments).ThenInclude(x => x.Cargos).ThenInclude(x => x.DischargeTerminal)
                .Include(x => x.Shipments).ThenInclude(x => x.Cargos).ThenInclude(x => x.ExportTerminal)
                .FirstOrDefaultAsync(x => x.Id == id && x.InstitutionCode == userInstitution);
            //rfidets.Shipments = await _shipmentRepo.GetAllShipmentsForRFI(id).ToListAsync();
            return rfidets;
        }

        public async Task<List<Container>> GetShipmentContainersAsync(int shipmentId)
        {
            var containers = await _conatinerRepo.GetAll().Where(x => x.ShipmentID== shipmentId)
                .Include(x => x.ContainerType)?.ToListAsync();
            return containers;
        }

        public IQueryable<RFIDetails> GetAll()
        {
            return _rfiDetailsRepo.GetAll();
        }

        public async Task UpdateRFIDetailsAsync(RFIDetails rfiDetails)
        {
            await _rfiDetailsRepo.Update(rfiDetails);
        }

        public async Task UpdateOnlyModifiedRFIDetailsFieldsAsync(RFIDetails rfiDetails)
        {
            var rfiDetailsToBeUpdated = await _rfiDetailsRepo.Find(rfiDetails.Id);
            rfiDetailsToBeUpdated.ExporterName = rfiDetails.ExporterName;
            rfiDetailsToBeUpdated.ExporterAddress = rfiDetails.ExporterAddress;
            rfiDetailsToBeUpdated.ExportTerminal = rfiDetails.ExportTerminal;
            rfiDetailsToBeUpdated.LoadingReferenceNumber = rfiDetails.LoadingReferenceNumber;
            rfiDetailsToBeUpdated.VesselName = rfiDetails.VesselName;
            rfiDetailsToBeUpdated.RegistryPort = rfiDetails.RegistryPort;
            rfiDetailsToBeUpdated.PreLiftingDate = rfiDetails.PreLiftingDate;
            rfiDetailsToBeUpdated.ImporterName = rfiDetails.ImporterName;
            rfiDetailsToBeUpdated.ImporterAddress = rfiDetails.ImporterAddress;
            rfiDetailsToBeUpdated.VesselIMONumber = rfiDetails.VesselIMONumber;
            rfiDetailsToBeUpdated.ShippingAgent = rfiDetails.ShippingAgent;
            rfiDetailsToBeUpdated.ShippingDate = rfiDetails.ShippingDate;
            rfiDetailsToBeUpdated.PreLiftingMeetingDate = rfiDetails.PreLiftingMeetingDate;
            rfiDetailsToBeUpdated.InspectionDate = rfiDetails.InspectionDate;
            rfiDetailsToBeUpdated.CommencementDate = rfiDetails.CommencementDate;
            rfiDetailsToBeUpdated.CompletionDate = rfiDetails.CompletionDate;
            await _rfiDetailsRepo.Update(rfiDetailsToBeUpdated);
        }

        public async Task<RFIDetails> FetchFormNXPDetailsFromTRMSAsync(string nxpNumber)
        {
            string nxpRequestURI = _config["TRMS1:NxpRequestURI"] + nxpNumber;


            RFIDetails newRFIDetails = new RFIDetails();
            TRMSNXPNumberResponse trmsNXPNoResponse = new TRMSNXPNumberResponse();
            TRMSToken trmsTokenResponse = await GetTokenAsync();

            using (HttpClient client = new HttpClient())
            {
                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsTokenResponse.AccessToken);
                client.DefaultRequestHeaders.Authorization = _authHeader;
                client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await client.GetAsync(nxpRequestURI);
                var json = await response.Content.ReadAsStringAsync();
                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseResult"].ToString() == "Application not found")
                    {
                        return null;
                    }
                }
                trmsNXPNoResponse = JsonConvert.DeserializeObject<TRMSNXPNumberResponse>(json);
            }
            return trmsNXPNoResponse.ConvertToRFIDetails();
        }

        private async Task<TRMSToken> GetTokenAsync(/*string instCode*/)
        {
            string username = _config["TRMS:Username"];
            string password = _config["TRMS:Password"];
            string tokenRequestURI = _config["TRMS:TokenRequestURI"];
            string formUsername = _config["TRMS:FormUsername"];
            string formPassword = _config["TRMS:FormPassword"];
            string grant_type = _config["TRMS:Grant_type"];

            TRMSToken trmsTokenResponse = new TRMSToken();

            using (HttpClient client = new HttpClient())
            {
                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic",
                                                                Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes($"{username}:{password}")));
                var formContent = new FormUrlEncodedContent(new[]
                                                                {
                                                                    new KeyValuePair<string, string>("username", formUsername),
                                                                    new KeyValuePair<string, string>("password", formPassword),
                                                                    new KeyValuePair<string, string>("grant_type", grant_type)
                                                                });
                client.DefaultRequestHeaders.Authorization = _authHeader;
                client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await client.PostAsync(tokenRequestURI, formContent);
                var json = await response.Content.ReadAsStringAsync();
                trmsTokenResponse = JsonConvert.DeserializeObject<TRMSToken>(json);
            }

            return trmsTokenResponse;
        }

        public IQueryable<RFIDetails> GetAllRFIDetailsForInstitution(string instCode) => GetAll().Where(x => x.InstitutionCode == instCode && x.IsInspectionReport);

        public IQueryable<RFIDetails> GetAllRFIDetailsForLoggedInUser(string userId) => GetAll().Where(x => x.AssignedPIAUserId == userId && x.IsInspectionReport);

        public async Task AssignMultipleRFIDetailsAsync(List<int> rfiIds, string loggedInUserId, string assignedUserId, string systemUserId)
        {
            foreach(var id in rfiIds)
            {
                var rfi = GetAll().Include(x => x.Shipments).FirstOrDefault(x => x.Id == id);
                rfi.AssignedPIAUserId = assignedUserId;
                rfi.AssignedByUserId = loggedInUserId;
                rfi.TaskStatus = WorkflowStatus.PENDING.ToString();

                if (rfi.InDocumentationPool == true)
                {
                    rfi.InDocumentationPool = false;
                    var existingShipment = rfi.Shipments.FirstOrDefault(x => x.IsInspectionReport && x.RFIDetailsId == id && x.HasLeftInspection && x.IsApproved != true && x.IsRejected != true);
                    if (existingShipment != null)
                    {
                        existingShipment.InDocumentationPool = false;
                        await _shipmentRepo.Update(existingShipment);
                    }
                }

                await _rfiDetailsRepo.Update(rfi);

                await _wfCommRepo.Insert(new WorkflowCommunication
                {
                    RFIDetailsId = id,
                    FromUserId = systemUserId, 
                    ToUserId = assignedUserId,
                    Message = $"You have been assigned RFI with NXP Number: {rfi.NxpNumber} to treat",
                    CreatedBy = loggedInUserId,
                    CreatedDate = DateTime.Now
                });
            }
        }

        public async Task AssignRFIDetailsAsync(int rfiId, string loggedInUserId, string assignedUserId, string subject, string message, string movementType)
        {
            var rfi = GetAll().FirstOrDefault(x => x.Id == rfiId);
            if (rfi.AssignedPIAUserId != loggedInUserId) return;
            var existingShipment = await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.IsInspectionReport && x.RFIDetailsId == rfiId && !x.HasLeftInspection);

            if (!string.IsNullOrWhiteSpace(assignedUserId))
            {
                var isAssignedUserAnOperationsManager = await _userManager.IsInRoleAsync(await _userManager.FindByIdAsync(assignedUserId), "INSPECTION MANAGER");
                var returningTaskShipment = await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.IsInspectionReport && x.RFIDetailsId == rfiId && x.HasLeftInspection && !x.IsApproved && !x.IsRejected);
                //This is for when documentation officer wants to return it back to the inspection manager
                if (returningTaskShipment != null && returningTaskShipment.HasLeftInspection && isAssignedUserAnOperationsManager)
                {
                    returningTaskShipment.HasLeftInspection = false;
                    returningTaskShipment.InDocumentationPool = false;
                    rfi.InDocumentationPool = false;
                    await _shipmentRepo.Update(returningTaskShipment);

                    var cargos = _cargoRepo.GetAll().Where(x => x.ShipmentId == returningTaskShipment.Id && x.ShipmentCode != null);
                    if (cargos != null)
                    {
                        foreach (var item in cargos)
                        {
                            item.IsActive = true;
                            await _cargoRepo.Update(item);
                        }
                    }
                }
            }
            if (movementType == "INSPECTION2DOCUMENTATION")
            {
                existingShipment.HasLeftInspection = true;
                existingShipment.InspectionManagerID = loggedInUserId;
                existingShipment.InspectionManager = (await _userManager.FindByIdAsync(loggedInUserId)).Name;
                existingShipment.InDocumentationPool = true;
                rfi.InDocumentationPool = true;
                await _shipmentRepo.Update(existingShipment);
            }
            
            if(movementType == "LAST_SHIPMENT")
            {
                rfi.HasSplitShipmentsFinished = true;
            }
            else if (movementType == "NOT_LAST_SHIPMENT")
            {
                rfi.HasSplitShipmentsFinished = false;
            }
            rfi.AssignedPIAUserId = String.IsNullOrWhiteSpace(assignedUserId)? null: assignedUserId;
            rfi.AssignedByUserId = loggedInUserId;
            await _rfiDetailsRepo.Update(rfi);
            await _wfCommRepo.Insert(new WorkflowCommunication
            {
                RFIDetailsId = rfiId,
                FromUserId = loggedInUserId,
                ToUserId = assignedUserId,
                Subject = subject,
                Message = message,
                CreatedBy = loggedInUserId,
                CreatedDate = DateTime.Now
            });
        }

        public async Task MarkAsCCIGeneratedAsync(int rfiID)
        {
            var markedRFI = await _rfiDetailsRepo.Find(rfiID);
            markedRFI.HasCCIBeenGenerated = true;
            await _rfiDetailsRepo.Update(markedRFI);
        }


        public async Task<DataTableResponse> GetOptionResponse(DataTableOptions options)
        {
            return await _rfiDetailsRepo.GetOptionResponse(options);
        }

        public async Task<DataTableResponse> GetOptionResponseWithSpec(DataTableOptions options, ISpecification<RFIDetails> spec)
        {
            return await _rfiDetailsRepo.GetOptionResponseWithSpec(options, spec);
        }
        public async Task<DataTableResponse> GetOptionResponseWithCriteriaAndSpec(DataTableOptions options, ISpecification<RFIDetails> spec)
        {
            return await _rfiDetailsRepo.GetOptionResponseWithSpecAndCriteria(options, spec);
        }
    }
}
