using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Interfaces
{
    internal interface IMemberShipRepository
    {
        int Add(MemberShip memberShip);
        int Update(MemberShip memberShip);
        int Delete(MemberShip memberShip);
        IEnumerable<MemberShip> GetAll();
        MemberShip? GetById(int id);
    }
}
