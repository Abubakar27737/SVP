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
    public class QualityGradeService : IQualityGradeService
    {
        private IQualityGradeRepo _qualityGradeRepo;

        public QualityGradeService(IQualityGradeRepo qualityGradeRepo)
        {
            _qualityGradeRepo = qualityGradeRepo;
        }

        public bool DoesItemExist(int id) => _qualityGradeRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _qualityGradeRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<QualityGrade> GetAll()
        {
            return _qualityGradeRepo.GetAll().Include(x => x.CargoType).Include(x => x.ModifiedByUser).Include(x => x.CreatedByUser);
        }

        public IQueryable<string> GetAllForSpecifiedCargoType(int cargoType)
        {
            return _qualityGradeRepo.GetAll().Where(x => x.CargoTypeId == cargoType).Select(x => x.Quality);
        }

        public async Task<QualityGrade> CreateAsync(QualityGrade qGrade, string userID)
        {
            qGrade.IsActive = true;
            qGrade.CreatedDate = DateTime.Now;
            qGrade.CreatedBy = userID;
            return await _qualityGradeRepo.Insert(qGrade);
        }

        public async Task<QualityGrade> GetById(int qGradeID)
        {
            return await _qualityGradeRepo.GetAll().FirstOrDefaultAsync(x => x.Id == qGradeID && x.IsActive);
        }

        public async Task DeactivateAsync(QualityGrade qGrade, string userID)
        {
            qGrade.IsActive = false;
            await UpdateAsync(qGrade, userID);
        }

        public async Task UpdateAsync(QualityGrade qGrade, string userID)
        {
            var newQGrade = await _qualityGradeRepo.Find(qGrade.Id);
            newQGrade.Quality = qGrade.Quality;
            newQGrade.CargoTypeId = qGrade.CargoTypeId;
            newQGrade.ModifiedBy = userID;
            newQGrade.ModifiedDate = DateTime.Now;
            await _qualityGradeRepo.Update(newQGrade);
        }
    }
}
