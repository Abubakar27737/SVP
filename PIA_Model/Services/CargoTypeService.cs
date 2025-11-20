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
    public class CargoTypeService : ICargoTypeService
    {
        private ICargoTypeRepo _cargoTypeRepo;
        private IInstitutionRepo _institutionTypeRepo;

        public CargoTypeService(ICargoTypeRepo cargoTypeRepo, IInstitutionRepo institutionTypeRepo)
        {
            _cargoTypeRepo = cargoTypeRepo;
            _institutionTypeRepo = institutionTypeRepo;
        }

        public bool DoesItemExist(int id) => _cargoTypeRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _cargoTypeRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<CargoType> GetAll()
        {
            return _cargoTypeRepo.GetAll().Where(x => x.IsActive);
        }

        public IQueryable<CargoType> GetAllForType(string piaCode)
        {
            var userInstitution = _institutionTypeRepo.GetAll().Include(x => x.InstitutionType).FirstOrDefault(x => x.InstitutionCode == piaCode);
            if (userInstitution == null) return null;
            switch (userInstitution.InstitutionType.Name)
            {
                case "Oil-Based PIA":
                    return _cargoTypeRepo.GetAll().Where(x => x.IsActive && x.PIAType == "OIL");
                case "Non-Oil Based PIA":
                    return _cargoTypeRepo.GetAll().Where(x => x.IsActive && x.PIAType == "NON_OIL");
                default:
                    return _cargoTypeRepo.GetAll().Where(x => x.IsActive);
            }
        }

        public async Task UpdateCargoTypeAsync(CargoType cargoType, string userID)
        {
            var updatedCT = await _cargoTypeRepo.Find(cargoType.Id);
            updatedCT.Name = cargoType.Name;
            updatedCT.HsCode = cargoType.HsCode;
            updatedCT.Description = cargoType.Description;
            updatedCT.PIAType = cargoType.PIAType;
            updatedCT.ModifiedBy = userID;
            updatedCT.ModifiedDate = DateTime.Now;
            await _cargoTypeRepo.Update(updatedCT);
        }

        public async Task DeactivateCargoTypeAsync(int cargoTypeId, string userID)
        {
            var updatedCT = await _cargoTypeRepo.Find(cargoTypeId);
            updatedCT.ModifiedBy = userID;
            updatedCT.ModifiedDate = DateTime.Now;
            updatedCT.IsActive = false;
            await _cargoTypeRepo.Update(updatedCT);
        }

        public async Task<CargoType> CreateCargoTypeAsync(CargoType cargoType, string userID)
        {
            cargoType.CreatedBy = userID;
            cargoType.CreatedDate = DateTime.Now;
            return await _cargoTypeRepo.Insert(cargoType);
        }

        public async Task<CargoType> GetById(int ctID)
        {
            return await _cargoTypeRepo.GetAll()
                .FirstOrDefaultAsync(x => x.Id == ctID && x.IsActive);
        }
    }
}
