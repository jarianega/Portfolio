using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("litterature")]
    public class LitteratureController : ControllerBase
    {
        [HttpGet("")]
        public List<Reference> GetLitterature()
        {
            return new List<Reference>
            {
                new Reference("Alshammari, A. & Aldribi, A.",
                "2021",
                "Apply machine learning techniques to detect malicious network traffic in cloud computing",
                "Journal of Big Data 8, nr. 9",
                "https://journalofbigdata.springeropen.com/articles/10.1186/s40537-021-00475-1"),

                new Reference("Bhandari, P.",
                "2023",
                "What is Machine Learning (ML) in Security? - A Quick Guide",
                "Xenonstack",
                "https://www.xenonstack.com/blog/machine-learning-security"),

                new Reference("Cloudflare",
                "2023",
                "What is a reverse proxy? Proxy servers explained",
                null,
                "https://www.cloudflare.com/learning/cdn/glossary/reverse-proxy/"),

                //new Reference("Hershberger, J.",
                //"2023",
                //"How to Block Data Exfiltration Before It Becomes a Full-Blown Breach",
                //"Intrusion",
                //"https://www.intrusion.com/blog/how-to-block-data-exfiltration-before-it-becomes-a-full-blown-breach/"),

                new Reference("John V.",
                "2022",
                "How to Secure a Network Service with a Reverse Proxy",
                "JSCAPE",
                "https://www.jscape.com/blog/securing-network-services-with-a-reverse-proxy"),

                new Reference("Kaspersky",
                "2023",
                "Hvad er en firewall? Definition og forklaring",
                null,
                "https://www.kaspersky.dk/resource-center/definitions/firewall"),

                new Reference("Marinho, T.",
                "2021",
                "A Deep Learning Approach to Web Application Firewall",
                "Medium",
                "https://medium.com/@tarcisioma/a-deep-learning-approach-to-web-application-firewall-c6190a9bd31a"),

                new Reference("Microsoft",
                "2023",
                "ML.NET Documentation",
                null,
                "https://learn.microsoft.com/en-us/dotnet/machine-learning/"),

                new Reference("Microsoft",
                "2023",
                "ML.NET Series",
                null,
                "https://learn.microsoft.com/en-us/shows/mlnet/?wt.mc_id=educationalmlnet-c9-niner"),

                new Reference("Microsoft",
                "2023",
                "YARP: The .NET Reverse proxy",
                null,
                "https://learn.microsoft.com/en-us/shows/on-net/yarp-the-net-reverse-proxy"),

                new Reference("Microsoft",
                "2023",
                "Documentation for YARP 2.0",
                null,
                "https://microsoft.github.io/reverse-proxy/articles/getting-started.html"),

                new Reference("Sajid, H.",
                "2023",
                "AI in Cybersecurity: 5 Crucial Applications",
                "V7",
                "https://www.v7labs.com/blog/ai-in-cybersecurity"),

                new Reference("Shaheed, A. & Bassam Kurdy, M. H. D.",
                "2022",
                "Web Application Firewall Using Machine Learning and Features Engineering",
                "Hindawi",
                "https://www.hindawi.com/journals/scn/2022/5280158/#abstract")
            };
        }
    }

    public record Reference(
        string Author, // Efternavn, Initialer 
        string Year,
        string Title,
        string? Publisher,
        string Link
        );
}
