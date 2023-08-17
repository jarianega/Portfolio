using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    public class LitteratureController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
