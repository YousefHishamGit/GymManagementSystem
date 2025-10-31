using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService PlanService;
        public PlanController(IPlanService planService )
        {
            PlanService = planService;
        }

       

        public IActionResult Index()
        {
            var data = PlanService.GetAllPlans();
            return View(data);
        }
        public IActionResult Details(int id) 
        {
            if(id <= 0) 
            {
               TempData["ErrorMessage"] = "Invalid Plan Id";
                return RedirectToAction(nameof(Index));
            }

            var data = PlanService.GetPlanById(id);
            if(data == null) 
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(data);

        }

        public IActionResult Edit(int id) 
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var data = PlanService.GetPlanToUpdate(id);
            if (data == null)
            {
                TempData["ErrorMessage"] = "Plan Can Not be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(data);
        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Data");
                return View(updatedPlan);
            }
            var isUpdated = PlanService.UpadtePlan(id, updatedPlan);
            if (!isUpdated)
            {
                TempData["ErrorMessage"] = "Plan Can Not be Updated";
                
            }
            else
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ToggleActivePlan(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var isToggled = PlanService.TogglePlanStatus(id);
            if (!isToggled)
            {
                TempData["ErrorMessage"] = "Plan Can Not be Toggled";
            }
            else
            {
                TempData["SuccessMessage"] = "Plan Toggled Successfully";
            }
            return RedirectToAction(nameof(Index));

        }
    }
}
