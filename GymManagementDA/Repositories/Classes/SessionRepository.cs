using GymManagementDA.Data.Context;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymMagementDbContext _dbContext;
        public SessionRepository(GymMagementDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Session> GetAllSessionsWithTrainersAndCategory()
        {
            return _dbContext.Sessions.Include(x => x.Trainer)
                                      .Include(x => x.Category)
                                      .ToList();
        }

        public Session? GetAllSessionsWithTrainersAndCategoryById(int sessionId)
        {
            return _dbContext.Sessions.Include(x => x.Trainer)
                                      .Include(x => x.Category)
                                      .FirstOrDefault(x => x.Id == sessionId);

        }

        public int GetCountOfBookedSolt(int sessionId)
        {
            return _dbContext.MemberSessions.Count(x => x.SessionId == sessionId);
        }
    }
}
