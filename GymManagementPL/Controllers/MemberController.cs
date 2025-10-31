using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class MemberController : Controller
    {

        private readonly IMemberService MemberService;
        public MemberController(IMemberService memberService)
        {
            MemberService = memberService;
        }



        public ActionResult Index()
        {
            var data = MemberService.GetAllMembers();
            return View(data);
        }
        public ActionResult MemberDetails(int Id)
        {
            if (Id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id Must be +ve Number";
                return RedirectToAction(nameof(Index));
            }
            var data = MemberService.GetMemberDetails(Id);
            if (data == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(data);
        }
        public ActionResult HealthRecordDetails(int Id)
        {
            if (Id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id Must be +ve Number";
                return RedirectToAction(nameof(Index));
            }
            var data = MemberService.GetMemberHealthRecord(Id);
            if (data == null)
            {
                TempData["ErrorMessage"] = "Member Health Record Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(data);
        }

        public ActionResult CreateMember()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateMember(CreateMemberViewModel createdMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Data");
                return View(createdMember);
            }

            var isCreated = MemberService.CreateMember(createdMember);
            if (!isCreated)
            {
                ModelState.AddModelError("CreateFailed", "Failed to Create Member");
                return View(createdMember);
            }
            else
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }


        }

        public ActionResult EditMember(int Id)
        {
            if (Id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id Must be +ve Number";
                return RedirectToAction(nameof(Index));
            }
            var data = MemberService.GetMemberToUpdate(Id);
            if (data == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(data);
        }
        [HttpPost]
        public ActionResult EditMember([FromRoute] int id, UpdatedMemberViewModel updatedMember)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedMember);
            }
            var isUpdated = MemberService.UpdateMember(id, updatedMember);
            if (isUpdated)
            {
                TempData["SuccessMessage"] = "Member Updated Successfully";



            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Update Member";

            }
            return RedirectToAction(nameof(Index));
        }


        public ActionResult DeleteMember([FromRoute]int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id Must be +ve Number";
                return RedirectToAction(nameof(Index));

            }
            var member = MemberService.GetMemberDetails(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MemberId = id;
            return View(model:member.Name);

        }

        [HttpPost]
        public ActionResult DeleteMemberConfirmed([FromForm] int id)
        {
            var isDeleted = MemberService.RemoveMember(id);
            if (isDeleted)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Delete Member";
            }
            return RedirectToAction(nameof(Index));


        }
    }
}
