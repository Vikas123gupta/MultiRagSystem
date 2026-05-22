using Microsoft.AspNetCore.Mvc;

namespace MultiRagSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
