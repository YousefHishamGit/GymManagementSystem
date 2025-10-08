using GymManagementDA.Data.Context;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Classes
{
    internal class HealthRecordRepository : IHealthRecordRepository
    {
        private readonly GymMagementDbContext _dbContext;

        public HealthRecordRepository(GymMagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(HealthRecord healthRecord)
        {
            _dbContext.HealthRecords.Add(healthRecord);
            return _dbContext.SaveChanges();
        }

        public int Delete(HealthRecord healthRecord)
        {
            _dbContext.HealthRecords.Remove(healthRecord);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<HealthRecord> GetAll()
        {
            return _dbContext.HealthRecords.ToList();
        }

        public HealthRecord? GetById(int id)
        {
            return _dbContext.HealthRecords.Find(id);
        }

        public int Update(HealthRecord healthRecord)
        {
            _dbContext.HealthRecords.Update(healthRecord);
            return _dbContext.SaveChanges();
        }
    }
}
