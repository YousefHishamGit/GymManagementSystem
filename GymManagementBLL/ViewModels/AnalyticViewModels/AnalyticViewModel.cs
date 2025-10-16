using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.AnalyticViewModels
{
    public  class AnalyticViewModel
    {
        public int TotalMember { get; set; }
        public int ActiveMember { get; set; }
        public int Trainers { get; set; }
        public int UpcomingSession { get;set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }
    }
}
