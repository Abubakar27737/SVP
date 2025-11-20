using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using PIA_Model.Helper;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public interface IService
    {
        /// <summary>
        /// Checks if an item with the id exist
        /// </summary>
        /// <param name="id"></param>
        /// <returns>true if it exist, otherwise false</returns>
        bool DoesItemExist(int id);

        /// <summary>
        /// Checks if an item with the id exist
        /// </summary>
        /// <param name="id"></param>
        /// <returns>true if it exist, otherwise false</returns>
        bool DoesItemExist(string id);
    }

    public interface IApplicationVariableService : IService
    {
        IQueryable<ApplicationVariable> GetAll();
        Task<ApplicationVariable> GetById(int avID);
        Task UpdateAsync(ApplicationVariable av, string userID);
        Task<ApplicationVariable> GetByNameAsync(string name);
        IQueryable<Country> GetAllCountries();
        Task UpdateCountryAsync(Country country, string userID);
        Task DeactivateCountryAsync(int countryId, string userID);
        Task<Country> CreateCountryAsync(Country country, string userID);
        Task<Country> GetCountryById(int countryID);
    }
    
    public interface IUserManagementService : IService
    {
        IQueryable<PIAUser> GetAllUsers();
        Task<PIAUser> GetUserAsync(ClaimsPrincipal User);
        Task<PIAUser> GetUserByUsernameAsync(string username);
        Task<PIAUser> GetUserByIdAsync(string userId);
        Task<List<string>> GetUserRoleNamesAsync(PIAUser user);
        Task<IdentityResult> CreateUserAsync(PIAUser user, string employeeId, string title, string username, string email, 
                                                string phoneNumber, string name, string institutionCode, bool isInternalUser);
        Task<string> GetUserGroupParentNameAsync(PIAUser user);
        Task<string> GetUserGroupChildNameAsync(PIAUser user);
        Task<string> GetUserWorkflowRoleNameAsync(PIAUser user);
        Task<bool> IsUserInstitutionActive(PIAUser user);
        Task<List<PIAUser>> GetUsersInRoleAsync(string roleName);
        Task<List<PIAUser>> GetInspectionAgentsForSpecifiedInstitutionAsync(string institutionCode, string roleName);
        Task<string> GeneratePasswordResetTokenAsync(PIAUser user);
        Task<List<PIAUser>> GetUsersInRoleWithinInstitutionAsync(string roleName, string instCode);
        Task<bool> IsUserInOilPIAAsync(PIAUser user);
        Task<bool> IsUserInOilPIAAsync(ClaimsPrincipal User);
        Task<bool> IsUserADOCUMENTATIONMANAGER(PIAUser user);
        //Task<IdentityResult> CreateExternalUserAsync(string password, string employeeId, string title, string username, string email, string phoneNumber, string name, string institutionCode,
        //                                    string createdBy, bool isInternalUser);
    }

    public interface IInstitutionService : IService
    {
        Task<Institution> FindInstitutionByIdAsync(string instCode);
        IQueryable<Institution> GetAll();
        Task UpdateAsync(Institution inst, string userID);
        Task<Institution> CreateAsync(Institution inst, string userID);
        Task DeactivateAsync(string instCode, string userID);
        Task UpdateDaemonCredentialsAsync(string daemonUsername, string daemonPassword, string instCode, string userID);
    }

    public interface IInstitutionTypeService : IService
    {
        IQueryable<InstitutionType> GetAll();
    }

    public interface IInspectionAttachmentService : IService
    {
        Task<string> AddFileAttachmentAsync(InspectionAttachment attachment, IFormFile file, int? chunk, string systemUserId, string userId, string[] permittedExtensions);
        IQueryable<InspectionAttachment> GetAll();
        Task DeleteAttachmentAsync(int id, string systemUserId, string assignedUserId);
        IQueryable<InspectionAttachment> GetAllAttachmentsForSpecifiedRFI(int rfiDetailsId);
        IQueryable<InspectionAttachment> GetAllAttachmentsForSpecifiedShipment(int shipmentId);
        Task AddFileAttachmentAsync(InspectionAttachment attachment, string userId, string subject, string message);
    }

    public interface IInspectionAttachmentTypeService : IService
    {
        IQueryable<InspectionAttachmentType> GetAll();
    }

    public interface IAuditTrailService : IService
    {
        IQueryable<AuditTrail> GetAll();
        Task<AuditTrail> AddAuditTrailItemAsync(AuditTrail auditTrail);
    }

    public interface IRegulatorService : IService
    {
        IQueryable<Regulator> GetAll();
        Task<Regulator> CreateAsync(Regulator regulator, string userID);
        Task UpdateAsync(Regulator regulator, string userID);
        Task<Regulator> GetById(int regulatorID);
        Task DeactivateAsync(Regulator regulator, string userID);
    }

    public interface ICargoTypeService : IService
    {
        Task<CargoType> CreateCargoTypeAsync(CargoType cargoType, string userID);
        Task DeactivateCargoTypeAsync(int cargoTypeId, string userID);
        IQueryable<CargoType> GetAll();
        IQueryable<CargoType> GetAllForType(string piaCode);
        Task<CargoType> GetById(int ctID);
        Task UpdateCargoTypeAsync(CargoType cargoType, string userID);
    }

    public interface ICargoTypeRegulatorService : IService
    {
        IQueryable<CargoTypeRegulator> GetAll();
    }

    public interface IRegulatorCertificateVerificationService : IService
    {
        IQueryable<RegulatorCertificateVerification> GetAll();
        IQueryable<RegulatorCertificateVerification> GetAllForRFI(int rfiDetailsId);
        IQueryable<RegulatorCertificateVerification> GetAllForShipment(int shipmentId);
        Task<RegulatorCertificateVerification> AddRegulatorCertificateVerificationAsync(RegulatorCertificateVerification rcv, string userId);
        Task<List<RegulatorCertificateVerification>> AddMultipleRegulatorCertificateVerificationAsync(List<RegulatorCertificateVerification> rcvs, string userId);
    }

    public interface IRFIDetailsService : IService
    {
        Task<RFIDetails> AddRFIDetailsAsync(RFIDetails rfiDetails);
        string GenerateUniqueRFIRegistrationToken(string RFINumber);
        Task<RFIDetails> GetRFIDetailsByRFINumber(string rfiNumber, bool isInspectionReport);
        (bool isHashCorrect, string rfiNumber) ConfirmRFIRegistrationToken(string registrationToken);
        Task<RFIDetails> GetRFIDetailsAsync(int id);
        Task<RFIDetails> GetRFIDetailsByNXPNumberAsync(string nxpNumber, bool isInspectionReport = true);
        IQueryable<RFIDetails> GetAll();
        int GetTotalNoOfApprovedRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis);
        int GetTotalNoOfPendingRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis);
        int GetTotalNoOfRejectedRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis);
        int GetTotalNoOfUnAssignedRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis);
        int GetTotalNoOfRFIs(string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis);
        Task<string> GetFolderNameAsync(int id);
        Task UpdateRFIDetailsAsync(RFIDetails rfiDetails);
        Task UpdateOnlyModifiedRFIDetailsFieldsAsync(RFIDetails rfiDetails);
        Task<List<IGrouping<int, RFIDetails>>> GroupRFIDetailsByStatusAndMonthAsync(string taskStatus, string dashboardOverviewPermissionStatus, PIAUser user, List<int> rfis);
        Task<RFIDetails> FetchFormNXPDetailsFromTRMSAsync(string nxpNumber);
        IQueryable<RFIDetails> GetAllRFIDetailsForInstitution(string instCode);
        IQueryable<RFIDetails> GetAllRFIDetailsForLoggedInUser(string userId);
        Task AssignRFIDetailsAsync(int rfiId, string loggedInUserId, string assignedUserId, string subject, string message, string movementType);
        Task AssignMultipleRFIDetailsAsync(List<int> rfiIds, string loggedInUserId, string assignedUserId, string systemUserId);
        Task MarkAsCCIGeneratedAsync(int rfiID);
        Task<DataTableResponse> GetOptionResponse(DataTableOptions options);
        Task<DataTableResponse> GetOptionResponseWithSpec(DataTableOptions options, ISpecification<RFIDetails> spec);
        Task<DataTableResponse> GetOptionResponseWithCriteriaAndSpec(DataTableOptions options, ISpecification<RFIDetails> spec);
        Task<RFIDetails> GetRFIDetailsWithInspectionShipmentsDetailsInLoggedInInstitutionAsync(int value, string userInstitution);
        Task CloseRFIShipmentForOil(int rfiDetailId, int shipmentId, string loggedInUser);
        Task<string> GenerateAndSaveCertificateNumber(string certType, int shipmentId);
        bool DoesNXPFormHaveShipmentInWorkflow(string nxpApplicationNumber);
        Task<List<Container>> GetShipmentContainersAsync(int shipmentId);
    }

    public interface ITerminalService : IService
    {
        IQueryable<Terminal> GetAll();
        Task<Terminal> CreateAsync(Terminal port, string userID);
        Task UpdateAsync(Terminal port, string userID);
        Task<Terminal> GetById(int regulatorID);
        Task DeactivateAsync(Terminal port, string userID);
        IQueryable<Terminal> FetchCorrespondingTerminals(int countryID);
        IQueryable<Terminal> FetchHomeTerminals();
        IQueryable<Terminal> GetAll(int portCountryId);
    }

    public interface IActualCargoQuantityService : IService
    {
        IQueryable<ActualCargoQuantity> GetAll();
        Task<ActualCargoQuantity> CreateAsync(ActualCargoQuantity qualityGrade, string userID);
        Task UpdateAsync(ActualCargoQuantity qualityGrade, string userID);
        Task<ActualCargoQuantity> GetById(int regulatorID);
        Task<List<ActualCargoQuantity>> GetByRFIId(int rfiId);
        Task<ActualCargoQuantity> GetByRFIAndName(int rfiId, string name);
        Task DeactivateAsync(ActualCargoQuantity qualityGrade, string userID);
    }

    public interface IQualityGradeService : IService
    {
        IQueryable<QualityGrade> GetAll();
        IQueryable<string> GetAllForSpecifiedCargoType(int cargoType);
        Task<QualityGrade> CreateAsync(QualityGrade qualityGrade, string userID);
        Task UpdateAsync(QualityGrade qualityGrade, string userID);
        Task<QualityGrade> GetById(int regulatorID);
        Task DeactivateAsync(QualityGrade qualityGrade, string userID);
    }

    public interface IWorkflowCommunicationService : IService
    {
        IQueryable<WorkflowCommunication> GetAll();
        Task<List<WorkflowCommunication>> GetAllWorkflowCommunicationLinkedWithSpecifiedRFIDetailsIdAsync(int RFIDetailsId);
        List<int> GetAllDistinctRFI_IDsFromAllCommunicationsMadeByUser(string userId);
    }

    public interface IContainerService : IService
    {
        Task<Container> CreateAsync(Container container, string userID);
        Task<ContainerType> CreateAsync(ContainerType containerType, string userID);
        Task DeactivateAsync(Container container, string userID);
        Task DeactivateContainerTypeAsync(ContainerType containerType, string userID);
        IQueryable<Container> GetAll();
        IQueryable<ContainerType> GetAllContainerType();
        Task<Container> GetById(int containerID);
        Task<ContainerType> GetContainerTypeById(int containerTypeID);
        Task UpdateAsync(Container container, string userID);
        Task UpdateAsync(ContainerType containerType, string userID);
    }

    public interface IShipmentService : IService
    {
        IQueryable<Shipment> GetAll();
        Task<Shipment> UpdateShipmentAsync(Shipment shipment, string userId);
        Task<Shipment> AddShipmentAsync(Shipment shipment, /*string userId,*/ List<Cargo> cargos);
        Task<Shipment> EditShipmentAsync(Shipment shipment, string userId);
        Task<List<Shipment>> AddInspectionReportShipmentsAsync(List<Shipment> shipments);
        Task DeleteShipmentAsync(int shipmentId);
        IQueryable<Country> FetchAllCountries();
        bool DoesNXPHaveAnyShipmentStillInWorkflow(int rfiID);
        Task<(decimal fob, decimal nessLevy)> EditCargoUnitPrice(int cargoID, decimal unitPrice, bool isOilBasedPIA);
        Task<Shipment> FetchShipmentById(int id);
        Task<bool> SaveInvoiceDetailsForShipment(int shipmentID, string invoiceRef, DateTime invoiceDate);
        Task SimpleShipmentUpdateAsync(Shipment shipment);
        Task DeleteContainerAsync(int id, string assignedUserId);
    }

    public interface IFxRequestService : IService
    {
        Task<string> AddFileAttachmentAsync(FxAttachment fxAttachment, IFormFile file, int? chunk, string filePath, string userId, string[] permittedExtensions);
        Task AppraiseAttachmentAsync(int attachmentid, bool isApproved, PIAUser user);
        Task AppraiseAttachmentAndAddCommunicationAsync(FxAttachment fxAttachment, PIAUser user);
        Task AppraiseFxRequestFormAsync(int fxRequestId, bool isApproved, string msg2Approver, string approverUserId, PIAUser user);
        Task AssignFxRequestAsync(int fxRequestId, string userId, string assignedUserId, string subject, string message);
        Task AssignMultipleFxRequestsAsync(List<int> fxRequestIds, string loggedInUserId, string assignedUserId);
        Task<FxAttachment> CreateFxAttachmentWithoutFileAsync(FxAttachment fxAttachment, string userID);
        Task<FxRequest> CreateFxRequestAsync(FxRequest fxRequest, PIAUser user);
        Task DeactivateFxRequestAsync(int fxRequestId, string userID);
        IQueryable<FxRequest> GetAll(PIAUser piaUser);
        IQueryable<FxAttachmentType> GetAllFxAttachmentTypes();
        IQueryable<FxWorkflowCommunication> GetAllFxWorkflowCommunications();
        Task<FxRequest> GetById(PIAUser piaUser, int fxRequestId);
        Task<FxAttachment> GetFxAttachmentById(int fxAttachmentId);
        Task<DataTableResponse> GetOptionResponse(DataTableOptions options);
        Task<DataTableResponse> GetOptionResponseWithCriteriaAndSpec(DataTableOptions options, ISpecification<FxRequest> spec);
        Task<DataTableResponse> GetOptionResponseWithSpec(DataTableOptions options, ISpecification<FxRequest> spec);
        Task<List<IGrouping<int, FxRequest>>> GroupFxRequestsByStatusAndMonthAsync(string fxStatus, PIAUser user);
        Task<string> MarkFxRequestStatusAsync(int fxRequestId, string userId, string status, IFormFile file, int? chunk, string targetFilePath, string[] permittedExtensions);
        Task SendToFIForCorrectionAsync(int fxRequestId, string userId, string correctionMessage);
        Task UpdateFxAttachmentWithoutFileAsync(string fxAttachmentTypeName, int fxRequestId, string userID);
        Task<FxRequest> UpdateFxRequestAsync(FxRequest fxRequest, PIAUser user);
        Task<decimal> UpdateTotalFxAmountAsync(decimal creditAmount, string userId);
        Task UpdateFxCurrencyAsync(FxCurrency fxCurrency, string userId);
        IQueryable<FxCurrency> GetAllCurrencies();
        Task<FxCurrency> CreateFxCurrencyAsync(FxCurrency fxCurrency, string userId);
        Task<decimal> GetRemainingApprovalBalanceAsync(PIAUser user);
        Task<List<FIStats>> GetFIStats();
        Task ApproveAllFxCurrencyAsync(string userId);
    }
}
