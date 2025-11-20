using Microsoft.EntityFrameworkCore;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public class ActualCargoQuantityService : IActualCargoQuantityService
    {
        private IActualCargoQuantityRepo _acQuantityRepo;

        public ActualCargoQuantityService(IActualCargoQuantityRepo acQuantityRepo)
        {
            _acQuantityRepo = acQuantityRepo;
        }

        public bool DoesItemExist(int id) => _acQuantityRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _acQuantityRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<ActualCargoQuantity> GetAll()
        {
            return _acQuantityRepo.GetAll().Include(x => x.ModifiedByUser).Include(x => x.CreatedByUser);
        }

        public async Task<ActualCargoQuantity> CreateAsync(ActualCargoQuantity acQuantity, string userID)
        {
            acQuantity.IsActive = true;
            acQuantity.CreatedDate = DateTime.Now;
            acQuantity.CreatedBy = userID;
            return await _acQuantityRepo.Insert(acQuantity);
        }

        public async Task<ActualCargoQuantity> GetById(int acQuantityID)
        {
            return await _acQuantityRepo.GetAll().FirstOrDefaultAsync(x => x.Id == acQuantityID && x.IsActive);
        }

        public async Task<List<ActualCargoQuantity>> GetByRFIId(int rfiId)
        {
            return await _acQuantityRepo.GetAll().Where(x => x.RFIDetailsId == rfiId && x.IsActive).ToListAsync();
        }

        public async Task<ActualCargoQuantity> GetByRFIAndName(int rfiId, string name)
        {
            return await _acQuantityRepo.GetAll().FirstOrDefaultAsync(x => x.RFIDetailsId == rfiId && x.CargoName == name && x.IsActive);
        }

        public async Task DeactivateAsync(ActualCargoQuantity acQuantity, string userID)
        {
            acQuantity.IsActive = false;
            await UpdateAsync(acQuantity, userID);
        }

        public async Task UpdateAsync(ActualCargoQuantity acQuantity, string userID)
        {
            var newACQuantity = await _acQuantityRepo.Find(acQuantity.Id);
            newACQuantity.CargoName = acQuantity.CargoName;
            newACQuantity.CargoType = acQuantity.CargoType;
            newACQuantity.RFIDetailsId = acQuantity.RFIDetailsId;
            newACQuantity.ModifiedBy = userID;
            newACQuantity.ModifiedDate = DateTime.Now;
            await _acQuantityRepo.Update(newACQuantity);
        }
    }
}
