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
    public class InstitutionTypeService : IInstitutionTypeService
    {
        private IInstitutionTypeRepo _institutionTypeRepo;

        public InstitutionTypeService(IInstitutionTypeRepo institutionTypeRepo)
        {
            _institutionTypeRepo = institutionTypeRepo;
        }

        public bool DoesItemExist(int id) => _institutionTypeRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _institutionTypeRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<InstitutionType> GetAll()
        {
            return _institutionTypeRepo.GetAll();
        }
    }
}
