using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{

    [Authorize(Roles ="SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService TrainerService;
        public TrainerController(ITrainerService trainerService)
        {
            TrainerService = trainerService;
        }



        public ActionResult Index()
        {
            var data = TrainerService.GetAllTrainers();
            return View(data);
        }
        public ActionResult CreateTrainer()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateTrainer(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Data");
                return View(model);
            }
            var isCreated = TrainerService.createTrainer(model);
            if (!isCreated)
            {
                ModelState.AddModelError("CreationFailed", "Trainer is Already Exist");
                return View(model);

            }
            else
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            
        }

        // GET: Trainer/Delete/5
        public ActionResult Delete(int id)
        {
            var trainer = TrainerService.GetTrainerDetails(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TrainerId = trainer.Id;
            return View();
        }

		// POST: Trainer/DeleteConfirmed
		[HttpPost]
        public ActionResult DeleteConfirmed(int id)
        {
            var result = TrainerService.RemoveTrainer(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete trainer";
            }


            return RedirectToAction(nameof(Index));
        }

        public ActionResult TrainerDetails(int id)
        {
            var trainer = TrainerService.GetTrainerDetails(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }


        public IActionResult Edit(int id)
        {
            var trainer = TrainerService.GetTrainerToUpdate(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }


        [HttpPost]
        public IActionResult Edit(int id, UpdatedTrainerViewModel updatedTrainer)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedTrainer);
            }
            var result = TrainerService.UpdateTrainer(id, updatedTrainer);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update trainer.";
            }

            return RedirectToAction(nameof(Index));

        }


    }
}
