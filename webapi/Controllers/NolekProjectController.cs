using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    public class NolekProjectController : ControllerBase
    {
        public IActionResult Index()
        {
            return Ok();
        }
    }
}
