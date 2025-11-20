using Microsoft.EntityFrameworkCore;
using PIA_Model.Helper;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public class RegulatorCertificateVerificationService : IRegulatorCertificateVerificationService
    {
        private IRegulatorCertificateVerificationRepo _rcvRepo;
        private IRFIDetailsRepo _rfiDetailsRepo;

        public RegulatorCertificateVerificationService(IRegulatorCertificateVerificationRepo rcvRepo, IRFIDetailsRepo rfiDetailsRepo)
        {
            _rcvRepo = rcvRepo;
            _rfiDetailsRepo = rfiDetailsRepo;
        }

        public bool DoesItemExist(int id) => _rcvRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _rcvRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<RegulatorCertificateVerification> GetAll()
        {
            return _rcvRepo.GetAll();
        }

        public IQueryable<RegulatorCertificateVerification> GetAllForRFI(int rfiDetailsId)
        {
            return _rcvRepo.GetAll().Where(x => x.RFIDetailsId == rfiDetailsId && x.IsVerified).Include(x => x.Regulator);
        }

        public IQueryable<RegulatorCertificateVerification> GetAllForShipment(int shipmentId)
        {
            return _rcvRepo.GetAll().Include(x => x.Shipment).Include(x => x.Regulator).Where(x => x.ShipmentId == shipmentId && x.IsVerified && x.Shipment.IsActive);
        }

        public async Task<RegulatorCertificateVerification> AddRegulatorCertificateVerificationAsync(RegulatorCertificateVerification rcv, string userId)
        {
            var existingCertificateVerification = _rcvRepo.GetAll().FirstOrDefault(x => x.RFIDetailsId == rcv.RFIDetailsId && x.RegulatorId == rcv.RegulatorId);
            if (existingCertificateVerification != null)
            {
                existingCertificateVerification.IsVerified = rcv.IsVerified;
                existingCertificateVerification.ModifiedBy = userId;
                existingCertificateVerification.ModifiedDate = DateTime.Now;

                await _rcvRepo.Update(existingCertificateVerification);
                return existingCertificateVerification;
            }
            else
            {
                rcv.CreatedDate = DateTime.Now;
                rcv.CreatedBy = userId;
                return await _rcvRepo.Insert(rcv);
            }
        }

        public async Task<List<RegulatorCertificateVerification>> AddMultipleRegulatorCertificateVerificationAsync(List<RegulatorCertificateVerification> rcvs, string userId)
        {
            List<RegulatorCertificateVerification> allRCVs = new List<RegulatorCertificateVerification>();
            var rfi = await _rfiDetailsRepo.GetAll().Include(x => x.Shipments).FirstOrDefaultAsync(x => x.Id == rcvs.ElementAt(0).RFIDetailsId);
            var shipment = rfi.Shipments.FirstOrDefault(x => !x.HasLeftInspection && !x.HasLeftInspection && !x.HasCertificateBeenGenerated);
            foreach (var item in rcvs)
            {
                item.ShipmentId = shipment.Id;
                var rcv = await AddRegulatorCertificateVerificationAsync(item, userId);
                allRCVs.Add(rcv);
            }
            return allRCVs;
        }

        public IList<RegulatorCertificateVerification> CreateNewVerification(List<RegulatorCertificateVerification> rcvList)
        {
            List<RegulatorCertificateVerification> rcvs = new List<RegulatorCertificateVerification>();
            foreach(var rcv in rcvList)
            {
                _rcvRepo.Insert(rcv);
                rcvs.Add(rcv);
            }
            return rcvs;
        }
    }
}
