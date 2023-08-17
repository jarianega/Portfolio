using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    public class LearningPlanController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
