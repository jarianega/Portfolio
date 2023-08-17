using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
