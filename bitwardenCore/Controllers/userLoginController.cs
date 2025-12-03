using bitwardenCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace bitwardenCore.Controllers
{
    public class userLoginController : Controller
    {
        mainModel db = new mainModel();
        public IActionResult login_page()
        {
            return View();
        }

        [HttpPost]
        public IActionResult on_Click(User user)
        {
            int Status = db.userLogin(user.Email, user.passwordHash);
            
            if(Status == -1)
            {
                TempData["msg"] = "Email not registered.";
                return View("login_page");
            }

            if (Status == -2)
            {
                TempData["msg"] = "Incorrect password";
                return View("login_page");
            }
            int uid = Status;
            HttpContext.Session.SetInt32("userid", uid);;
            return RedirectToAction("home_Page","userHome");
        }
    }
}
