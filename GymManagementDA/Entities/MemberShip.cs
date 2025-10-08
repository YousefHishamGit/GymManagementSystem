using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Entities
{
    public class MemberShip:BaseEntity
    {
        //start => createdAt

        public DateTime EndDate { get; set; }
        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now)
                {
                    return "Expired";
                }
                return "Active";
            }
        }


        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;


        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;


        


    }
}
