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
    public class InstitutionService : IInstitutionService
    {
        private IInstitutionRepo _institutionRepo;

        public InstitutionService(IInstitutionRepo institutionRepo)
        {
            _institutionRepo = institutionRepo;
        }

        public bool DoesItemExist(int id) => throw new ArgumentException();

        public bool DoesItemExist(string id) => _institutionRepo.GetAll().Any(item => item.InstitutionCode.ToString() == id);

        public IQueryable<Institution> GetAll()
        {
            return _institutionRepo.GetAll().Where(x => x.IsActive).Include(x => x.InstitutionType);
        }

        public async Task<Institution> FindInstitutionByIdAsync(string instCode)
        {
            return await GetAll().Include(x => x.InstitutionType).FirstOrDefaultAsync(x => x.InstitutionCode == instCode);
        }

        public async Task UpdateAsync(Institution inst, string userID)
        {
            var institution = await _institutionRepo.Find(inst.InstitutionCode);
            institution.Address = inst.Address;
            institution.Email = inst.Email;
            institution.InstitutionTypeId = inst.InstitutionTypeId;
            institution.Name = inst.Name;
            institution.PhoneNumber = inst.PhoneNumber;
            institution.ModifiedBy = userID;
            institution.ModifiedDate = DateTime.Now;
            await _institutionRepo.Update(institution);
        }

        public async Task UpdateDaemonCredentialsAsync(string daemonUsername, string daemonPassword, string instCode, string userID)
        {
            var institution = await _institutionRepo.Find(instCode);
            institution.DaemonUsername = daemonUsername;
            institution.DaemonPassword = daemonPassword;
            institution.ModifiedBy = userID;
            institution.ModifiedDate = DateTime.Now;
            await _institutionRepo.Update(institution);
        }

        public async Task DeactivateAsync(string instCode, string userID)
        {
            var institution = await _institutionRepo.Find(instCode);
            institution.IsActive = false;
            institution.ModifiedBy = userID;
            institution.ModifiedDate = DateTime.Now;
            await _institutionRepo.Update(institution);
        }

        public async Task<Institution> CreateAsync(Institution inst, string userID)
        {
            inst.CreatedDate = DateTime.Now;
            inst.CreatedBy = userID;
            inst.IsActive = true;
            return await _institutionRepo.Insert(inst);
        }
    }
}
