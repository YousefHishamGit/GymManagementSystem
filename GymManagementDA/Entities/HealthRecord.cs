    using GymManagementDA.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Entities
{
    public class HealthRecord:BaseEntity
    {
        public int Height{ get; set; }
        public int Weight{ get; set; }
        public BloodType BloodType{ get; set; }
        public string? Note { get; set; }
        //lastUpdate=> updateAd 
    }
}
