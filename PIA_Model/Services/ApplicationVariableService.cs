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
    public class ApplicationVariableService : IApplicationVariableService
    {
        private IApplicationVariableRepo _appVariableRepo;
        private ICountryRepo _countryRepo;

        public ApplicationVariableService(IApplicationVariableRepo appVariableRepo, ICountryRepo countryRepo)
        {
            _appVariableRepo = appVariableRepo;
            _countryRepo = countryRepo;
        }

        public bool DoesItemExist(int id) => _appVariableRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _appVariableRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<ApplicationVariable> GetAll()
        {
            return _appVariableRepo.GetAll().Include(x => x.ModifiedByUser).Include(x => x.CreatedByUser);
        }

        public async Task UpdateAsync(ApplicationVariable av, string userID)
        {
            var updatedAV = await _appVariableRepo.Find(av.Id);
            updatedAV.Value = av.Value;
            updatedAV.ModifiedBy = userID;
            updatedAV.ModifiedDate = DateTime.Now;
            await _appVariableRepo.Update(updatedAV);
        }

        public async Task<ApplicationVariable> GetById(int avID)
        {
            return await _appVariableRepo.GetAll()
                .FirstOrDefaultAsync(x => x.Id == avID && x.IsActive);
        }

        public async Task<ApplicationVariable> GetByNameAsync(string name)
        {
            return await _appVariableRepo.GetAll()
                .FirstOrDefaultAsync(x => x.VariableName == name && x.IsActive);
        }

        public IQueryable<Country> GetAllCountries()
        {
            return _countryRepo.GetAll().Where(x => x.IsActive);
        }

        public async Task UpdateCountryAsync(Country country, string userID)
        {
            var updatedCT = await _countryRepo.Find(country.ID);
            updatedCT.Name = country.Name;
            updatedCT.Type = country.Type;
            updatedCT.ModifiedBy = userID;
            updatedCT.ModifiedDate = DateTime.Now;
            await _countryRepo.Update(updatedCT);
        }

        public async Task DeactivateCountryAsync(int countryId, string userID)
        {
            var updatedCT = await _countryRepo.Find(countryId);
            updatedCT.ModifiedBy = userID;
            updatedCT.ModifiedDate = DateTime.Now;
            updatedCT.IsActive = false;
            await _countryRepo.Update(updatedCT);
        }

        public async Task<Country> CreateCountryAsync(Country country, string userID)
        {
            country.CreatedBy = userID;
            country.CreatedDate = DateTime.Now;
            return await _countryRepo.Insert(country);
        }

        public async Task<Country> GetCountryById(int countryID)
        {
            return await _countryRepo.GetAll()
                .FirstOrDefaultAsync(x => x.ID == countryID && x.IsActive);
        }
    }
}
