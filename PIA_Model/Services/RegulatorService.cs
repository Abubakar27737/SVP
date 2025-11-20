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
    public class RegulatorService : IRegulatorService
    {

        private IRegulatorRepo _regulatorRepo;

        public RegulatorService(IRegulatorRepo regulatorRepo)
        {
            _regulatorRepo = regulatorRepo;
        }

        public bool DoesItemExist(int id) => _regulatorRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _regulatorRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<Regulator> GetAll()
        {
            return _regulatorRepo.GetAll().Where(x => x.IsActive);
        }

        public async Task<Regulator> CreateAsync(Regulator regulator, string userID)
        {
            regulator.IsActive = true;
            regulator.CreatedDate = DateTime.Now;
            regulator.CreatedBy = userID;
            return await _regulatorRepo.Insert(regulator);
        }

        public async Task<Regulator> GetById(int regulatorID)
        {
            return await _regulatorRepo.GetAll().FirstOrDefaultAsync(x => x.Id == regulatorID && x.IsActive);
        }

        public async Task DeactivateAsync(Regulator regulator, string userID)
        {
            regulator.IsActive = false;
            await UpdateAsync(regulator, userID);
        }

        public async Task UpdateAsync(Regulator regulator, string userID)
        {
            var newRegulator = await _regulatorRepo.Find(regulator.Id);
            newRegulator.Name = regulator.Name;
            newRegulator.ModifiedBy = userID;
            newRegulator.ModifiedDate = DateTime.Now;
            await _regulatorRepo.Update(newRegulator);
        }
    }
}
