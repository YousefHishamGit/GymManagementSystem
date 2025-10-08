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
    internal class PlanRepository : IPlanRepository
    {
        private readonly GymMagementDbContext _dbContext;
        public PlanRepository(GymMagementDbContext dbContext)
        {

            _dbContext = dbContext;
        }

        public int Add(Plan plan)
        {
            _dbContext.Plans.Add(plan);
            return _dbContext.SaveChanges();
        }

        public int Delete(Plan plan)
        {
            _dbContext.Plans.Remove(plan);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<Plan> GetAll()
        {
            return _dbContext.Plans.ToList();
        }

        public Plan? GetById(int id)
        {
            return _dbContext.Plans.Find(id); 
        }

        public int Update(Plan plan)
        {
            _dbContext.Plans.Update(plan);
            return _dbContext.SaveChanges();
        }
    }
}
