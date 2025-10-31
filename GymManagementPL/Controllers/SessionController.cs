using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService SessionService;
        public SessionController(ISessionService sessionService)
        {
            SessionService = sessionService;
        }



        public IActionResult Index()
        {
            var data = SessionService.GettAllSessions();
            return View(data);
        }
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(nameof(Index));
            }
            var data = SessionService.GetSessionById(id);
            if (data == null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(data);
        }

        public IActionResult Create()
        {

            LoadTrainersDropDown();
            LoadCategoriesDropDown();
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateSessionViewModel createdSession)
        {
            if (!ModelState.IsValid)
            {
                LoadCategoriesDropDown();
                LoadTrainersDropDown();
                return View(createdSession);
            }
            var isCreated = SessionService.CreateSession(createdSession);
            if (isCreated)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create Session";
                LoadCategoriesDropDown();
                LoadTrainersDropDown();
                return View(createdSession);

            }
        }

        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(nameof(Index));
            }
            var session = SessionService.GetSessionById(id);

            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.SessionId = session.Id;
            return View();
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = SessionService.DeleteSession(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Session deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Session cannot be deleted";
            }
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(nameof(Index));
            }
            var session = SessionService.GetSessionForUpdate(id);

            if (session == null)
            {
                TempData["ErrorMessage"] = "Session cannot be updated";
                return RedirectToAction(nameof(Index));
            }

            LoadTrainersDropDown();
            return View(session);
        }

        [HttpPost]
        public IActionResult Edit(int id, UpdatedSessionViwMode updatedSession)
        {
            if (!ModelState.IsValid)
            {
                LoadTrainersDropDown();
                return View(updatedSession);
            }
            var result = SessionService.UpdateSession(id, updatedSession);

            if (result)
            {
                TempData["SuccessMessage"] = "Session updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update session.";
            }

            return RedirectToAction(nameof(Index));
        }

        #region  Methods
        public void LoadCategoriesDropDown()
        {
            var Categories = SessionService.GetCategoriesForDropDown();
          
            ViewBag.Categories = new SelectList(Categories, "Id", "CategoryName");
            if (ViewBag.Categories is null)
            {
                ViewBag.Categories = new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }
        public void LoadTrainersDropDown()
        {
            var trainers = SessionService.GetTrainersForDropDown();
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
        #endregion
    }
}
