using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class HomeController : Controller
    {
        public ViewResult Index()
        {
            return View();
        }

        public JsonResult Trainers()
        {
            var Trainers = new List<Trainer>()
            {
                new Trainer() { Name = "John Doe", Phone = "1233434" },
                new Trainer() { Name = "Mark Doe", Phone = "123223434" }
            };
            return Json(Trainers);
        }

        public RedirectResult Redirect()
        {
            return Redirect("https://x.com/vespermilf/status/2133029351415296061");
        }

        public ContentResult Content()
        {
            return Content("<h1>Thank You for visiting our website!</h1>" , "text/html");
        }

        public FileResult DownloadFile()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" , "css", "site.css");
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "text/css", "DownloadSite.css");
        }
        public EmptyResult Empty()
        {
            return new EmptyResult();
        }
    }
}
