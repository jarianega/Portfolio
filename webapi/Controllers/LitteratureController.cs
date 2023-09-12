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
                "https://learn.microsoft.com/en-us/shows/mlnet/?wt.mc_id=educationalmlnet-c9-niner",
                "https://learn.microsoft.com/en-us/shows/on-net/yarp-the-net-reverse-proxy",
                "https://www.jscape.com/blog/securing-network-services-with-a-reverse-proxy",
                "https://www.cloudflare.com/learning/cdn/glossary/reverse-proxy/",
                "https://www.intrusion.com/blog/ransomware-prevention-strategies-for-mssps-in-2023/",
                "https://www.v7labs.com/blog/ai-in-cybersecurity",
                "https://www.kaspersky.dk/resource-center/definitions/firewall",
                "https://www.xenonstack.com/blog/machine-learning-security",
                "https://www.hindawi.com/journals/scn/2022/5280158/#abstract",
                "https://medium.com/@tarcisioma/a-deep-learning-approach-to-web-application-firewall-c6190a9bd31a"
            };
        }
    }
}
