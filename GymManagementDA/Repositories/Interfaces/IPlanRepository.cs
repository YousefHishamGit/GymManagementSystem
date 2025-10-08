using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Interfaces
{
    internal interface IPlanRepository
    {
        int Add(Plan plan);
        int Update(Plan plan);
        int Delete(Plan plan);
        IEnumerable<Plan> GetAll();
        Plan? GetById(int id);
    }
}
