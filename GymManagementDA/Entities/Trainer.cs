using GymManagementDA.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Entities
{
    public class Trainer:GymUser
    {
        public Specialties Specialty { get; set; }
        //hire date => createAt

        public ICollection<Session> TrainerSessions { get; set; } = null!;
    }
}
