using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Entities
{
    public class MemberSession:BaseEntity
    {
        //bookingdate=> createdAt
        public bool IsAttended { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int SessionId    { get; set; }
        public Session Session { get; set; }=null!;
    }
}
