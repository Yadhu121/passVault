using Microsoft.AspNetCore.Mvc;
using bitwardenCore.Models;

namespace bitwardenCore.Controllers
{
    public class userInsertController : Controller
    {
        mainModel db = new mainModel();
        public IActionResult user_Insert()
        {
            return View();
        }
        [HttpPost]
        public IActionResult on_click(User user)
        {
            int Status = db.userInsert(user.Email, user.passwordHash);

            if (Status == -1)
            {
                TempData["msg"] = "Email already registered.";
                return View("user_Insert");
            }
            return RedirectToAction("login_page", "userLogin");
        }

    }
}
