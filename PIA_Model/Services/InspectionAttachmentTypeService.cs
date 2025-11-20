using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PIA_Model.Services
{
    public class InspectionAttachmentTypeService : IInspectionAttachmentTypeService
    {
        private IInspectionAttachmentTypeRepo _iaTypeRepo;

        public InspectionAttachmentTypeService(IInspectionAttachmentTypeRepo iaTypeRepo)
        {
            _iaTypeRepo = iaTypeRepo;
        }

        public bool DoesItemExist(int id) => _iaTypeRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _iaTypeRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<InspectionAttachmentType> GetAll()
        {
            return _iaTypeRepo.GetAll();
        }

        public IQueryable<InspectionAttachmentType> GetAllActive()
        {
            return _iaTypeRepo.GetAll().Where(x => x.IsActive);
        }
    }
}
