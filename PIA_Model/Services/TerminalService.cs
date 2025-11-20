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
    public class TerminalService : ITerminalService
    {
        private ITerminalRepo _terminalRepo;

        public TerminalService(ITerminalRepo terminalRepo)
        {
            _terminalRepo = terminalRepo;
        }

        public bool DoesItemExist(int id) => _terminalRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _terminalRepo.GetAll().Any(item => item.Id.ToString() == id);
        public IQueryable<Terminal> FetchCorrespondingTerminals(int countryID) => _terminalRepo.GetAll().Where(x => x.CountryID == countryID);
        public IQueryable<Terminal> FetchHomeTerminals() => _terminalRepo.GetAll().Include(x => x.Country).Where(x => x.Country.Name.ToUpper() == "NIGERIA");

        public IQueryable<Terminal> GetAll()
        {
            return _terminalRepo.GetAll().Include(x => x.Country).Include(x => x.ModifiedByUser).Include(x => x.CreatedByUser);
        }

        public IQueryable<Terminal> GetAll(int portCountryId)
        {
            return _terminalRepo.GetAll().Include(x => x.Country).Include(x => x.ModifiedByUser).Include(x => x.CreatedByUser).Where(x => x.CountryID == portCountryId);
        }

        public async Task<Terminal> CreateAsync(Terminal port, string userID)
        {
            port.IsActive = true;
            port.CreatedDate = DateTime.Now;
            port.CreatedBy = userID;
            return await _terminalRepo.Insert(port);
        }

        public async Task<Terminal> GetById(int portID)
        {
            return await _terminalRepo.GetAll().FirstOrDefaultAsync(x => x.Id == portID && x.IsActive);
        }

        public async Task DeactivateAsync(Terminal port, string userID)
        {
            port.IsActive = false;
            await UpdateAsync(port, userID);
        }

        public async Task UpdateAsync(Terminal port, string userID)
        {
            var newPort = await _terminalRepo.Find(port.Id);
            newPort.Name = port.Name;
            newPort.ModifiedBy = userID;
            newPort.ModifiedDate = DateTime.Now;
            await _terminalRepo.Update(newPort);
        }
    }
}
