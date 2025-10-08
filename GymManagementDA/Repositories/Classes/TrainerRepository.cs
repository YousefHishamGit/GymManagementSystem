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
    internal class TrainerRepository : ITranierRepository
    {
        private readonly GymMagementDbContext _DbContext;
        public TrainerRepository(GymMagementDbContext dbContext)
        {
            _DbContext = dbContext;

        }
        public int Add(Trainer trainer)
        {
            
            _DbContext.Add(trainer);
            return _DbContext.SaveChanges();
        }

        public int Delete(Trainer trainer)
        {
            
            _DbContext.Remove(trainer);
            return _DbContext.SaveChanges();
        }

        public IEnumerable<Trainer> GetAll()=> _DbContext.Trainers.ToList();
        

        public Trainer? GetById(int id)=> _DbContext.Trainers.Find(id);


        public int Update(Trainer trainer)
        {
            
            _DbContext.Update(trainer);
            return _DbContext.SaveChanges();
        }
    }
}
