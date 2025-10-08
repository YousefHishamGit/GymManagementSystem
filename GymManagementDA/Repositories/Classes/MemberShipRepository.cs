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
    internal class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymMagementDbContext _dbContext;

        public MemberShipRepository(GymMagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public int Add(MemberShip memberShip)
        {
            _dbContext.Add(memberShip);
            return _dbContext.SaveChanges();
            
        }

        public int Delete(MemberShip memberShip)
        {
            
            _dbContext.Remove(memberShip);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<MemberShip> GetAll()
        {
            return _dbContext.MemberShips.ToList();
        }

        public MemberShip? GetById(int id)
        {
            return _dbContext.MemberShips.Find(id);
        }

        public int Update(MemberShip memberShip)
        {
            _dbContext.Update(memberShip);
            return _dbContext.SaveChanges();
        }
    }
}
