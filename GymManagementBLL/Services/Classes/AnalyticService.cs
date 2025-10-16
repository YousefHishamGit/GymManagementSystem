using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.AnalyticViewModels;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class AnalyticService : IAnalyticService
    {
        public IUnitOfWork UnitOfWork { get; }
        public AnalyticService(IUnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }


     

        public AnalyticViewModel GetAnalyticData()
        {
            var sessionRepo = UnitOfWork.GetRepository<Session>();
            return new AnalyticViewModel
            {
                TotalMember = UnitOfWork.GetRepository<Member>().GetAll().Count(),
                ActiveMember = UnitOfWork.GetRepository<MemberShip>().GetAll(m => m.Status=="Active").Count(),
                Trainers = UnitOfWork.GetRepository<Trainer>().GetAll().Count(),
                UpcomingSession = sessionRepo.GetAll(s => s.StartDate>DateTime.Now).Count(),
                OngoingSessions = sessionRepo.GetAll(s => s.StartDate<=DateTime.Now && s.EndDate>=DateTime.Now).Count(),
                CompletedSessions = sessionRepo.GetAll(s => s.EndDate<DateTime.Now).Count(),


            };
        }
    }
}
