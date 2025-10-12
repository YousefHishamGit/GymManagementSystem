using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    internal class PlanService : IPlanService
    {
        public IUnitOfWork _UnitOfWork { get; }

        public PlanService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }



        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _UnitOfWork.GetRepository<Plan>().GetAll();
            if (Plans is null || !Plans.Any()) return [];
            return Plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,
            });
        }

        public PlanViewModel? GetPlanById(int PlanId)
        {
            var plan = _UnitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan == null) return null;
            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive,
                Price = plan.Price,

            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var plan = _UnitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan == null || plan.IsActive == false || hasActiveMemberShips(PlanId)) return null;
            return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };



        }



        public bool UpadtePlan(int planId, UpdatePlanViewModel UpdatedPlan)
        {
            try
            {
                var plan = _UnitOfWork.GetRepository<Plan>().GetById(planId);
                if (plan == null || hasActiveMemberShips(planId)) return false;
                plan.Description = UpdatedPlan.Description;
                plan.DurationDays = UpdatedPlan.DurationDays;
                plan.Price = UpdatedPlan.Price;
                plan.UpdatedAt = DateTime.Now;
                _UnitOfWork.GetRepository<Plan>().Update(plan);
                return _UnitOfWork.saveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"update Plan is failed:{ex} " );
                return false;
            }
        }
        public bool TogglePlanStatus(int planId)
        {
            var plan = _UnitOfWork.GetRepository<Plan>().GetById(planId);   
            if (plan == null || hasActiveMemberShips(planId)) return false;
            plan.IsActive =!plan.IsActive;
            plan.UpdatedAt= DateTime.Now;
            try
            {
                _UnitOfWork.GetRepository<Plan>().Update(plan);
                return _UnitOfWork.saveChanges() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Toggle Plan status failed: {ex}");
                return false;
            }

            



        }



        private  bool hasActiveMemberShips(int planId)
        {
            var activeMember = _UnitOfWork.GetRepository<MemberShip>()
                                .GetAll(x => x.PlanId == planId && x.Status=="Active");
            return activeMember.Any();

        }
    }
}
