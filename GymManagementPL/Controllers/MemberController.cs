using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Index(int id)
        {
            return RedirectToRoute("Trainers", new { action = "GetTrainers" });
        }

        public ActionResult GetTrainers(string name)
        {
            return View();  
        }

        public ActionResult CreateTrainers()
        {
            return View();
        }
    }
}
