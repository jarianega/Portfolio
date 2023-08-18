using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("litterature")]
    public class LitteratureController : ControllerBase
    {
        [HttpGet("")]
        public List<string> GetLitterature()
        {
            return new List<string>
            {
                "Kilde",
                "Kilde"
            };
        }
    }
}
