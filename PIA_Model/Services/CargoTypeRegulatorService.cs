using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public class CargoTypeRegulatorService : ICargoTypeRegulatorService
    {
        private ICargoTypeRegulatorRepo _cargoTypeRegulatorRepo;

        public CargoTypeRegulatorService(ICargoTypeRegulatorRepo cargoTypeRegulatorRepo)
        {
            _cargoTypeRegulatorRepo = cargoTypeRegulatorRepo;
        }

        public bool DoesItemExist(int id) => _cargoTypeRegulatorRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _cargoTypeRegulatorRepo.GetAll().Any(item => item.Id.ToString() == id);

        public async Task<CargoTypeRegulator> CreateCargoTypeRegulatorAsync(CargoTypeRegulator cargoTypeRegulator)
        {
            return await _cargoTypeRegulatorRepo.Insert(cargoTypeRegulator);
        }

        public IQueryable<CargoTypeRegulator> GetAll()
        {
            return _cargoTypeRegulatorRepo.GetAll();
        }

        public IQueryable<CargoTypeRegulator> GetAllForCargoType(int cargoTypeId)
        {
            return _cargoTypeRegulatorRepo.GetAll().Where(x => x.CargoTypeId == cargoTypeId && x.IsActive);
        }
    }
}
