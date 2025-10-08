using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Interfaces
{
    internal interface IMemberSessionRepository
    {

        int Add(MemberSession memberSession);
        int Update(MemberSession memberSession);
        int Delete(MemberSession memberSession);
        IEnumerable<MemberSession> GetAll();
        MemberSession? GetById(int id);
    }
}
