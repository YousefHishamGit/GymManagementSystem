using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Interfaces
{
    public interface ISessionRepository:IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllSessionsWithTrainersAndCategory();
        int GetCountOfBookedSolt(int sessionId);
        Session? GetAllSessionsWithTrainersAndCategoryById(int sessionId);

    }
}
