using Microsoft.AspNetCore.Mvc;

namespace UrunTakip.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (email =="admin" && password == "123")
            {
                HttpContext.Session.SetString("user", email);
                return RedirectToAction("Index", "Product");
            }
            ViewBag.Error = "Hatalı giriş";
            return View();
        }
    }
}
