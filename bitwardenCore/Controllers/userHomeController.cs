using Microsoft.AspNetCore.Mvc;
using bitwardenCore.Models;

namespace bitwardenCore.Controllers
{
    public class userHomeController : Controller
    {
        mainModel db = new mainModel();
        public IActionResult home_Page()
        {
            int? userId = HttpContext.Session.GetInt32("userid");
            if(userId == null)
                return RedirectToAction("login_page", "userLogin");
            var items = db.homeContent(userId.Value);
            return View(items);
        }

        [HttpPost]
        public IActionResult home_page(string siteName, string Username, string pass)
        {
            int? userID = HttpContext.Session.GetInt32("userid");
            if (userID == null)
                return RedirectToAction("login_page", "userLogin");

            db.home(userID.Value, siteName, Username, pass);

            TempData["msg"] = "Saved successfully.";
            return RedirectToAction("home_Page");
        }
    }
}
