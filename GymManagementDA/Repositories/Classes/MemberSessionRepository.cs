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
    internal class MemberSessionRepository : IMemberSessionRepository
    {
        private readonly GymMagementDbContext _dbContext;

        public MemberSessionRepository(GymMagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(MemberSession memberSession)
        {
            _dbContext.Add(memberSession);
            return _dbContext.SaveChanges();
            
        }

        public int Delete(MemberSession memberSession)
        {
            _dbContext.Remove(memberSession);
            return _dbContext.SaveChanges();
           

        }

        public IEnumerable<MemberSession> GetAll()
        {
            return _dbContext.MemberSessions.ToList();
        }

        public MemberSession? GetById(int id)
        {
            return _dbContext.MemberSessions.Find(id);
        }

        public int Update(MemberSession memberSession)
        {
            _dbContext.Update(memberSession);
            return _dbContext.SaveChanges();
         
        }
    }
}
