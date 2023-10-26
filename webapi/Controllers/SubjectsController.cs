using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("subjects")]
    public class SubjectsController : Controller
    {
        [HttpGet("software-security")]
        public TextResponse SoftwareSecurity()
        {
            return new TextResponse("Software sikkerhed i webapplikationer (herunder HTTP(S) requests og API)");
        }

        [HttpGet("machine-learning")]
        public TextResponse MachineLearning()
        {
            return new TextResponse("Machine learning algoritmer, begreber mv.");
        }
    }
}
