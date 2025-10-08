using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Entities
{
    public class Member:GymUser
    {
        //joinedDate=> createdAt => change it name only
        public string? Photo { get; set; }

        public HealthRecord HealthRecord { get; set; } = null!;


        public ICollection<MemberShip> memberShips { get; set; }=null!;
        public ICollection<MemberSession> memberSessions { get; set; } = null!;

    }
}
