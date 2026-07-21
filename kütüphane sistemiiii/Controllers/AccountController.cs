using Microsoft.AspNetCore.Mvc;

namespace kütüphane_sistemiiii.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "1234")
            {
                return RedirectToAction("Index", "Book");
            }

            ViewBag.Error = "Hatalı giriş!";
            return View();
        }
    }
}