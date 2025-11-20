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
    public class WorkflowCommunicationService : IWorkflowCommunicationService
    {
        private IWorkflowCommunicationRepo _wfCommRepo;

        public WorkflowCommunicationService(IWorkflowCommunicationRepo wfCommRepo)
        {
            _wfCommRepo = wfCommRepo;
        }

        public bool DoesItemExist(int id) => _wfCommRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _wfCommRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<WorkflowCommunication> GetAll()
        {
            return _wfCommRepo.GetAll();
        }

        public async Task<List<WorkflowCommunication>> GetAllWorkflowCommunicationLinkedWithSpecifiedRFIDetailsIdAsync(int RFIDetailsId)
        {
            return await _wfCommRepo.GetAll().Where(x => x.RFIDetailsId == RFIDetailsId).Include(x => x.FromPIAUser).Include(x => x.ToPIAUser).ToListAsync();
        }

        public List<int> GetAllDistinctRFI_IDsFromAllCommunicationsMadeByUser(string userId)
        {
            var rfiResultUsingMessageSender = _wfCommRepo.GetAll().Where(x => x.FromUserId == userId).Select(x => x.RFIDetailsId).Distinct();
            var rfiResultUsingMessageReceiver = _wfCommRepo.GetAll().Where(x => x.ToUserId == userId).Select(x => x.RFIDetailsId).Distinct();
            return rfiResultUsingMessageSender.Union(rfiResultUsingMessageReceiver).ToList();
        }

    }
}
