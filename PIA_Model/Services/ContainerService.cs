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
    public class ContainerService : IContainerService
    {
        private IContainerRepo _containerRepo;
        private IContainerTypeRepo _containerTypeRepo;

        public ContainerService(IContainerRepo containerRepo, IContainerTypeRepo containerTypeRepo)
        {
            _containerRepo = containerRepo;
            _containerTypeRepo = containerTypeRepo;
        }

        public bool DoesItemExist(int id)
        {
            return _containerRepo.GetAll().Any(x => x.ID == id);
        }

        public bool DoesItemExist(string id)
        {
            return _containerRepo.GetAll().Any(x => x.ID.ToString() == id);
        }

        public IQueryable<Container> GetAll()
        {
            return _containerRepo.GetAll().Include(x => x.ModifiedByUser).Include(x => x.CreatedByUser);
        }

        public async Task<Container> CreateAsync(Container container, string userID)
        {
            container.IsActive = true;
            container.CreatedDate = DateTime.Now;
            container.CreatedBy = userID;
            return await _containerRepo.Insert(container);
        }

        public async Task<Container> GetById(int containerID)
        {
            return await _containerRepo.GetAll().FirstOrDefaultAsync(x => x.ID == containerID && x.IsActive);
        }

        public async Task DeactivateAsync(Container container, string userID)
        {
            container.IsActive = false;
            await UpdateAsync(container, userID);
        }

        public async Task UpdateAsync(Container container, string userID)
        {
            var newContainer = await _containerRepo.Find(container.ID);
            newContainer.Number = container.Number;
            newContainer.ShipmentID = container.ShipmentID;
            newContainer.ContainerTypeID = container.ContainerTypeID;
            newContainer.ModifiedBy = userID;
            newContainer.ModifiedDate = DateTime.Now;
            await _containerRepo.Update(newContainer);
        }

        public IQueryable<ContainerType> GetAllContainerType()
        {
            return _containerTypeRepo.GetAll().Include(x => x.ModifiedByUser).Include(x => x.CreatedByUser);
        }

        public async Task<ContainerType> CreateAsync(ContainerType containerType, string userID)
        {
            containerType.IsActive = true;
            containerType.CreatedDate = DateTime.Now;
            containerType.CreatedBy = userID;
            return await _containerTypeRepo.Insert(containerType);
        }

        public async Task<ContainerType> GetContainerTypeById(int containerTypeID)
        {
            return await _containerTypeRepo.GetAll().FirstOrDefaultAsync(x => x.ID == containerTypeID && x.IsActive);
        }

        public async Task DeactivateContainerTypeAsync(ContainerType containerType, string userID)
        {
            containerType.IsActive = false;
            await UpdateAsync(containerType, userID);
        }

        public async Task UpdateAsync(ContainerType containerType, string userID)
        {
            var newContainerType = await _containerTypeRepo.Find(containerType.ID);
            newContainerType.Name = containerType.Name;
            newContainerType.Description = containerType.Description;
            newContainerType.ModifiedBy = userID;
            newContainerType.ModifiedDate = DateTime.Now;
            await _containerTypeRepo.Update(newContainerType);
        }
    }
}
