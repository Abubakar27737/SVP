using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Repos
{
    public interface IRepo<T> where T : BaseEntity
    {
        /// <summary>
        /// Get All Objects for a type T
        /// </summary>
        /// <returns>List of all inserted Objects</returns>
        IQueryable<T> GetAll();

        /// <summary>
        /// Get object by id
        /// </summary>
        /// <param name="id">(int) id of the object to be retrieved</param>
        /// <returns>the object</returns>
        Task<T> Find(int id);

        /// <summary>
        /// Get object by id
        /// </summary>
        /// <param name="id">(string) id of the object to be retrieved</param>
        /// <returns>the object</returns>
        Task<T> Find(string id);

        /// <summary>
        /// Add object to the database
        /// </summary>
        /// <param name="item">the object to be added</param>
        /// <returns> the object after insertion</returns>
        Task<T> Insert(T item);

        /// <summary>
        /// Add List Of Objects to the database
        /// </summary>
        /// <param name="item">List of type T</param>
        /// <returns>Inserted objects</returns>
        Task<IList<T>> InsertBulk(IList<T> items);

        /// <summary>
        /// Update Object
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        Task Update(T item);

        /// <summary>
        /// Delete Object
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task Delete(int id);

        /// <summary>
        /// Get Objects by Specifications
        /// </summary>
        /// <param name="specs"></param>
        /// <returns></returns>
        Task<IEnumerable<T>> GetBySpecsAsync(ISpecification<T> specs);

        Task<T> GetFirstBySpecsAsync(ISpecification<T> specs);

        /// <summary>
        /// Get Data Table Response, Providing Data Table Options which will be provided by the plugin
        /// </summary>
        /// <param name="options">Data Table Plugin Options, will be provided by the plugin</param>
        /// <returns></returns>
        Task<DataTableResponse> GetOptionResponse(DataTableOptions options);
        /// <summary>
        /// Get Data Table Response, Providing Data Table Options which will be provided by the plugin
        /// Accepts Specification for further Including navigation properties.
        /// </summary>
        /// <param name="options"></param>
        /// <param name="specs"></param>
        /// <returns></returns>
        Task<DataTableResponse> GetOptionResponseWithSpec(DataTableOptions options, ISpecification<T> specs);
        /// <summary>
        /// Get Data Table Response, Providing Data Table Options which will be provided by the plugin
        /// Accepts Specification for further preFiltering or Including navigation properties.
        /// </summary>
        /// <param name="options"></param>
        /// <param name="specs"></param>
        /// <returns></returns>
        Task<DataTableResponse> GetOptionResponseWithSpecAndCriteria(DataTableOptions options, ISpecification<T> specs);
    }

    public interface IApplicationVariableRepo : IRepo<ApplicationVariable>
    {
        ApplicationVariable FindByName(string Name);
    }

    public interface ITerminalRepo : IRepo<Terminal>
    {
    }

    public interface IRegulatorRepo : IRepo<Regulator>
    {
    }

    public interface IAuditTrailRepo : IRepo<AuditTrail>
    {
    }

    public interface ICargoTypeRepo : IRepo<CargoType>
    {
    }

    public interface IShipmentRepo : IRepo<Shipment>
    {
        IQueryable<Shipment> GetAllShipmentsForRFI(int rfiDetailsId);
    }

    public interface ICargoTypeRegulatorRepo : IRepo<CargoTypeRegulator>
    {
    }

    public interface IRegulatorCertificateVerificationRepo : IRepo<RegulatorCertificateVerification>
    {
    }

    public interface IInspectionAttachmentRepo : IRepo<InspectionAttachment>
    {
    }

    public interface IInspectionAttachmentTypeRepo : IRepo<InspectionAttachmentType>
    {
    }

    public interface IInstitutionRepo : IRepo<Institution>
    {
    }

    public interface IInstitutionTypeRepo : IRepo<InstitutionType>
    {
    }

    public interface IQualityGradeRepo : IRepo<QualityGrade>
    {
    }

    public interface IActualCargoQuantityRepo : IRepo<ActualCargoQuantity>
    {
    }

    public interface ICargoRepo : IRepo<Cargo>
    {
    }

    public interface IRFIDetailsRepo : IRepo<RFIDetails>
    {
    }

    public interface IWorkflowCommunicationRepo : IRepo<WorkflowCommunication>
    {
    }

    public interface IContainerRepo : IRepo<Container>
    {
    }

    public interface IContainerTypeRepo : IRepo<ContainerType>
    {
    }

    public interface ICountryRepo : IRepo<Country>
    {
    }

    public interface ITRMSRejectionReasonRepo : IRepo<TRMSRejectionReason>
    {
    }
}
