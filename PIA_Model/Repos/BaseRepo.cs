using Microsoft.EntityFrameworkCore;
using PIA_Model.Contexts;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Helper.Extensions;
using PIA_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Repos
{
    public class BaseRepo<T> : IRepo<T> where T : BaseEntity
    {
        protected PIADbContext _context;

        public BaseRepo(PIADbContext context)
        {
            _context = context;
        }

        public IQueryable<T> GetAll() => _context.Set<T>();

        public virtual async Task Delete(int id)
        {
            var obj = await _context.Set<T>().FindAsync(id);
            _context.Set<T>().Remove(obj);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<T> Find(int id) => await _context.Set<T>().FindAsync(id);

        public virtual async Task Delete(string id)
        {
            var obj = await _context.Set<T>().FindAsync(id);
            _context.Set<T>().Remove(obj);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<T> Find(string id) => await _context.Set<T>().FindAsync(id);

        public virtual async Task<T> Insert(T item)
        {
            _context.Set<T>().Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public virtual async Task<IList<T>> InsertBulk(IList<T> items)
        {
            _context.Set<T>().AddRange(items);
            await _context.SaveChangesAsync();
            return items;
        }

        public virtual async Task Update(T item)
        {
            _context.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _context.SaveChangesAsync();
            //return item;
        }

        public async Task<IEnumerable<T>> GetBySpecsAsync(ISpecification<T> spec)
        {
            // return the result of the query using the specification's criteria expression
            return await _context.Set<T>()
                                    .IncludeExpressions(spec.Includes)
                                    .IncludeByNames(spec.IncludeStrings)
                                    .Where(spec.Criteria)
                                    .ToListAsync();
        }
        public async Task<T> GetFirstBySpecsAsync(ISpecification<T> spec)
        {
            return await _context.Set<T>()
                                    .IncludeExpressions(spec.Includes)
                                    .IncludeByNames(spec.IncludeStrings)
                                    .Where(spec.Criteria)
                                    .FirstOrDefaultAsync();
        }

        public async Task<DataTableResponse> GetOptionResponse(DataTableOptions options)
        {
            return await _context.Set<T>().GetOptionResponseAsync<T>(options);
        }
        public async Task<DataTableResponse> GetOptionResponseWithSpec(DataTableOptions options, ISpecification<T> spec)
        {
            var data = await _context.Set<T>()
                                                .IncludeExpressions(spec.Includes)
                                                .IncludeByNames(spec.IncludeStrings)
                                                .GetOptionResponseAsync<T>(options);

            return data;
        }
        public async Task<DataTableResponse> GetOptionResponseWithSpecAndCriteria(DataTableOptions options, ISpecification<T> spec)
        {
            var data = await _context.Set<T>()
                                                .IncludeExpressions(spec.Includes)
                                                .IncludeByNames(spec.IncludeStrings)
                                                .Where(spec.Criteria)
                                                .GetOptionResponseAsync<T>(options);

            return data;
        }


    }

        public class ApplicationVariableRepo : BaseRepo<ApplicationVariable>, IApplicationVariableRepo
    {
        public ApplicationVariableRepo(PIADbContext context) : base(context)
        {

        }

        public ApplicationVariable FindByName(string Name)
        {
            return GetAll().FirstOrDefault(x => x.VariableName == Name);
        }
    }

    public class ShipmentRepo : BaseRepo<Shipment>, IShipmentRepo
    {
        public ShipmentRepo(PIADbContext context) : base(context)
        {

        }

        public IQueryable<Shipment> GetAllShipmentsForRFI(int rfiDetailsId)
        {
            return GetAll().Where(x => x.RFIDetailsId == rfiDetailsId && x.IsActive);
        }
    }

    public class TerminalRepo : BaseRepo<Terminal>, ITerminalRepo
    {
        public TerminalRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class AuditTrailRepo : BaseRepo<AuditTrail>, IAuditTrailRepo
    {
        public AuditTrailRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class RegulatorRepo : BaseRepo<Regulator>, IRegulatorRepo
    {
        public RegulatorRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class InspectionAttachmentRepo : BaseRepo<InspectionAttachment>, IInspectionAttachmentRepo
    {
        public InspectionAttachmentRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class CargoRepo : BaseRepo<Cargo>, ICargoRepo
    {
        public CargoRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class InspectionAttachmentTypeRepo : BaseRepo<InspectionAttachmentType>, IInspectionAttachmentTypeRepo
    {
        public InspectionAttachmentTypeRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class InstitutionRepo : BaseRepo<Institution>, IInstitutionRepo
    {
        public InstitutionRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class InstitutionTypeRepo : BaseRepo<InstitutionType>, IInstitutionTypeRepo
    {
        public InstitutionTypeRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class RFIDetailsRepo : BaseRepo<RFIDetails>, IRFIDetailsRepo
    {
        public RFIDetailsRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class WorkflowCommunicationRepo : BaseRepo<WorkflowCommunication>, IWorkflowCommunicationRepo
    {
        public WorkflowCommunicationRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class CargoTypeRepo : BaseRepo<CargoType>, ICargoTypeRepo
    {
        public CargoTypeRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class QualityGradeRepo : BaseRepo<QualityGrade>, IQualityGradeRepo
    {
        public QualityGradeRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class ActualCargoQuantityRepo : BaseRepo<ActualCargoQuantity>, IActualCargoQuantityRepo
    {
        public ActualCargoQuantityRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class ContainerRepo : BaseRepo<Container>, IContainerRepo
    {
        public ContainerRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class ContainerTypeRepo : BaseRepo<ContainerType>, IContainerTypeRepo
    {
        public ContainerTypeRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class CountryRepo : BaseRepo<Country>, ICountryRepo
    {
        public CountryRepo(PIADbContext context) : base(context)
        {

        }
    }

    public class CargoTypeRegulatorRepo : BaseRepo<CargoTypeRegulator>, ICargoTypeRegulatorRepo
    {
        public CargoTypeRegulatorRepo(PIADbContext context) : base(context)
        {

        }

        public override async Task<CargoTypeRegulator> Insert(CargoTypeRegulator item)
        {
            if (!GetAll().Any(x => x.IsActive && x.CargoTypeId == item.CargoTypeId && x.RegulatorId == item.RegulatorId))
                return await base.Insert(item);
            await base.Update(item);
            return null;
        }
    }

    public class RegulatorCertificateVerificationRepo : BaseRepo<RegulatorCertificateVerification>, IRegulatorCertificateVerificationRepo
    {
        public RegulatorCertificateVerificationRepo(PIADbContext context) : base(context)
        {

        }

        //public override async Task<RegulatorCertificateVerification> Insert(RegulatorCertificateVerification item)
        //{
        //    if (!GetAll().Any(x => x.IsActive && x.RegulatorId == item.RegulatorId && x.RFIDetailsId == item.RFIDetailsId))
        //        return await base.Insert(item);
        //    await base.Update(item);
        //    return item;
        //}
    }

    public class TRMSRejectionReasonRepo : BaseRepo<TRMSRejectionReason>, ITRMSRejectionReasonRepo
    {
        public TRMSRejectionReasonRepo(PIADbContext context) : base(context)
        {

        }
    }
}
