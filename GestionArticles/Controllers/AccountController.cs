using Microsoft.AspNetCore.Mvc;

namespace GestionArticles.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

    }
}
