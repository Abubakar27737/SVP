using Microsoft.Extensions.Configuration;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PIA_Model.Services
{
    public class AuditTrailService : IAuditTrailService
    {
        private IAuditTrailRepo _auditTrailRepo;
        private readonly string _systemUserUsername;

        public AuditTrailService(IAuditTrailRepo auditTrailRepo, IConfiguration config)
        {
            _auditTrailRepo = auditTrailRepo;
            _systemUserUsername = config.GetValue<string>("SYSTEM_USERNAME");
        }

        public bool DoesItemExist(int id) => _auditTrailRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _auditTrailRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<AuditTrail> GetAll()
        {
            return _auditTrailRepo.GetAll();
        }

        public async System.Threading.Tasks.Task<AuditTrail> AddAuditTrailItemAsync(AuditTrail auditTrail)
        {
            auditTrail.CreatedDate = DateTime.Now; auditTrail.CreatedBy = _systemUserUsername; auditTrail.IsActive = true;
            return await _auditTrailRepo.Insert(auditTrail);
        }
    }
}
