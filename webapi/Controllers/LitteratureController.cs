using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;
using static System.Net.WebRequestMethods;

namespace webapi.Controllers
{
    [Route("litterature")]
    public class LitteratureController : ControllerBase
    {
        [HttpGet("")]
        public List<Reference> GetLitterature()
        {
            var references = new List<Reference>
            {
                new Reference(
                    "Ahmad, A.",
                    "2017",
                    "Load Balancer vs. Reverse Proxy vs. API Gateway",
                    "Medium",
                    "https://medium.com/geekculture/load-balancer-vs-reverse-proxy-vs-api-gateway-e9ec5809180c"),

                //new Reference(
                //    "Alshammari, A. & Aldribi, A.",
                //    "2021",
                //    "Apply machine learning techniques to detect malicious network traffic in cloud computing",
                //    "Journal of Big Data 8, nr. 9",
                //    "https://journalofbigdata.springeropen.com/articles/10.1186/s40537-021-00475-1"),

                new Reference(
                    "Bhandari, P.",
                    "2023",
                    "What is Machine Learning (ML) in Security? - A Quick Guide",
                    "Xenonstack",
                    "https://www.xenonstack.com/blog/machine-learning-security"),

                new Reference(
                    "Chen, H.",
                    "2018",
                    "The Definitive Guide to TensorFlow.NET",
                    null,
                    "https://tensorflownet.readthedocs.io/en/latest/FrontCover.html"),

                new Reference(
                    "Cloudflare",
                    "2023",
                    "What is a reverse proxy? Proxy servers explained",
                    null,
                    "https://www.cloudflare.com/learning/cdn/glossary/reverse-proxy/"),

                new Reference(
                    "Decker, A.",
                    "2022",
                    "Cybersecurity: The Ulmtimate Guide to Defending Against Cyber Attacks",
                    "HubSpot",
                    "https://blog.hubspot.com/marketing/cybersecurity?hubs_content=blog.hubspot.com%2Fwebsite%2Fapi-security&hubs_content-cta=%20cybersecurity"),

                new Reference(
                    "freeCodeCamp.org",
                    "2022",
                    "Machine Learning for Everybody – Full Course",
                    "Youtube",
                    "https://www.youtube.com/watch?v=i_LwzRVP7bg"),

                new Reference(
                    "Grewal, D.",
                    "2023",
                    "API Gateway vs API Proxy: Understanding The Difference",
                    "Kong",
                    "https://konghq.com/blog/engineering/api-gateway-vs-api-proxy-understanding-the-differences"),

                new Reference(
                    "John V.",
                    "2022",
                    "How to Secure a Network Service with a Reverse Proxy",
                    "JSCAPE",
                    "https://www.jscape.com/blog/securing-network-services-with-a-reverse-proxy"),

                new Reference(
                    "Jovanović, M.",
                    "2023",
                    "Implementing an API Gateway For Microservices With YARP",
                    null,
                    "https://www.milanjovanovic.tech/blog/implementing-an-api-gateway-for-microservices-with-yarp"),

                new Reference(
                    "Juviler, J.",
                    "2023",
                    "API Security Best Practices: 10+ Tips to Keep Your Data Safe",
                    "HubSpot",
                    "https://blog.hubspot.com/website/api-security#types-of-cyberattacks"),

                new Reference(
                    "Kaspersky",
                    "2023",
                    "Hvad er en firewall? Definition og forklaring",
                    null,
                    "https://www.kaspersky.dk/resource-center/definitions/firewall"),

                new Reference(
                    "Kaspersky",
                    "2023",
                    "IP-spoofing: sådan virker det, og sådan undgår du det",
                    null,
                    "https://www.kaspersky.dk/resource-center/threats/ip-spoofing"),

                new Reference(
                    "Kaspersky",
                    "2023",
                    "Kend de forskellige slags malware",
                    null,
                    "https://www.kaspersky.dk/resource-center/threats/types-of-malware"),

                //new Reference(
                //    "Marinho, T.",
                //    "2021",
                //    "A Deep Learning Approach to Web Application Firewall",
                //    "Medium",
                //    "https://medium.com/@tarcisioma/a-deep-learning-approach-to-web-application-firewall-c6190a9bd31a"),

                new Reference(
                    "MDN web docs",
                    "2023",
                    "Types of attacks",
                    null,
                    "https://developer.mozilla.org/en-US/docs/Web/Security/Types_of_attacks"),

                new Reference(
                    "Microsoft",
                    "2023",
                    "What is ML.NET?",
                    null,
                    "https://dotnet.microsoft.com/en-us/learn/ml-dotnet/what-is-mldotnet"),

                new Reference(
                    "Microsoft",
                    "2023",
                    "ML.NET Documentation",
                    null,
                    "https://learn.microsoft.com/en-us/dotnet/machine-learning/"),

                new Reference(
                    "Microsoft",
                    "2023",
                    "ML.NET Series",
                    null,
                    "https://learn.microsoft.com/en-us/shows/mlnet/?wt.mc_id=educationalmlnet-c9-niner"),

                new Reference(
                    "Microsoft",
                    "2023",
                    "ASP.NET Core security topics",
                    null,
                    "https://learn.microsoft.com/en-us/aspnet/core/security/?view=aspnetcore-8.0"),

                new Reference(
                    "Microsoft",
                    "2023",
                    "YARP: The .NET Reverse proxy",
                    null,
                    "https://learn.microsoft.com/en-us/shows/on-net/yarp-the-net-reverse-proxy"),

                new Reference(
                    "Microsoft",
                    "2023",
                    "Documentation for YARP 2.0",
                    null,
                    "https://microsoft.github.io/reverse-proxy/articles/getting-started.html"),

                new Reference(
                    "OWASP",
                    "2021",
                    "OWASP Top Ten",
                    null,
                    "https://owasp.org/www-project-top-ten/#tab=OWASP_Top_10_for_2017_Release_Candidate_2"),

                new Reference(
                    "OWASP",
                    "2023",
                    "DotNet Security Cheat Sheet",
                    null,
                    "https://cheatsheetseries.owasp.org/cheatsheets/DotNet_Security_Cheat_Sheet.html"),

                new Reference(
                    "Palo Alto Networks",
                    "2023",
                    "What Is a WAF? Web Application Firexall Explained",
                    null,
                    "https://www.paloaltonetworks.com/cyberpedia/what-is-a-web-application-firewall"),

                new Reference(
                    "Palo Alto Networks",
                    "2023",
                    "What Is API Security",
                    null,
                    "https://www.paloaltonetworks.com/cyberpedia/what-is-api-security"),

                new Reference(
                    "Port Swigger",
                    "2023",
                    "Web Securtiy",
                    null,
                    "https://portswigger.net/web-security/all-topics"),

                new Reference(
                    "Pubal, J.",
                    "2021",
                    "Web Application Firewalls",
                    "SANS Institute",
                    "https://sansorg.egnyte.com/dl/70ml4jyHfO"),

                new Reference(
                    "Quantopian",
                    "2018",
                    "Classification and Regression in Machine Learning",
                    "Youtube",
                    "https://www.youtube.com/watch?v=TJveOYsK6MY"),

                new Reference(
                    "Rishikesh roy",
                    "2023",
                    "Load Balancer vs Reverse Proxy vs API Gateway",
                    "LinkedIn",
                    "https://www.linkedin.com/pulse/load-balancer-vs-reverse-proxy-api-gateway-rishikesh-roy"),

                new Reference(
                    "Sajid, H.",
                    "2023",
                    "AI in Cybersecurity: 5 Crucial Applications",
                    "V7",
                    "https://www.v7labs.com/blog/ai-in-cybersecurity"),

                new Reference(
                    "Shaheed, A. & Bassam Kurdy, M. H. D.",
                    "2022",
                    "Web Application Firewall Using Machine Learning and Features Engineering",
                    "Hindawi",
                    "https://www.hindawi.com/journals/scn/2022/5280158/#abstract"),

                new Reference(
                    "Simplilearn",
                    "2020",
                    "Classification In Machine Learning | Machine Learning Tutorial | Python Training | Simplilearn",
                    "Youtube",
                    "https://www.youtube.com/watch?v=xG-E--Ak5jg"),

                new Reference(
                    "Särökaari, N.",
                    "2012",
                    "How to identify malicious HTTP Requests",
                    "SANS Institute",
                    "https://www.giac.org/paper/gwapt/3526/identify-malicious-http-requests/130350"),

                new Reference(
                    "Tech With Tim",
                    "2023",
                    "Introduction to Machine Learning",
                    "Youtube",
                    "https://www.youtube.com/watch?v=FIpbrnbVfJk"),

                new Reference(
                    "Thompson, K.",
                    "2023",
                    "The 10 Most Common Website Security Attacks (and Hw to Protect Yourself)",
                    "Tripwire",
                    "https://www.tripwire.com/state-of-security/most-common-website-security-attacks-and-how-to-protect-yourself"),

                new Reference(
                    "Wildermuth, S.",
                    "2022",
                    "YARP: I Did It Again",
                    "Code Magazine",
                    "https://www.codemag.com/Article/2209031/YARP-I-Did-It-Again"),

                new Reference(
                    "3Blue1Brown",
                    "2017",
                    "But what is a neural network? Chapter 1, Deep learning",
                    "Youtube",
                    "https://www.youtube.com/watch?v=aircAruvnKk"),

                new Reference(
                    "3Blue1Brown",
                    "2017",
                    "Gradient descent, how neural networks learn. Chapter 2, Deep learning",
                    "Youtube",
                    "https://www.youtube.com/watch?v=IHZwWFHWa-w"),

                new Reference(
                    "3Blue1Brown",
                    "2017",
                    "What is backpropagation really doing? Chapter 3, Deep learning",
                    "Youtube",
                    "https://www.youtube.com/watch?v=Ilg3gGewQ5U"),

                //new Reference(
                //  "3Blue1Brown",
                //  "2017",
                //  "Backpropagation calculus. Chapter 4, Deep learning",
                //  "Youtube",
                //  "https://www.youtube.com/watch?v=tIeHLnjs5U8"),

                new Reference(
                    "码农乱弹",
                    "2020",
                    "Keras for C#/ .NET",
                    "Youtube",
                    "https://www.youtube.com/watch?v=bNnHD07enRU&t=28s"),

                new Reference(
                    "freeCodeCamp.org",
                    "2022",
                    "Python TensorFlow for Machine Learning – Neural Network Text Classification Tutorial",
                    "Youtube",
                    "https://www.youtube.com/watch?v=VtRLrQ3Ev-U&t=5453s"),

                new Reference(
                    "Gottsegen, G.",
                    "2023",
                    "Machine Learning in Cybersecurity: How It Works and Companies to Know",
                    "Built In",
                    "https://builtin.com/artificial-intelligence/machine-learning-cybersecurity"),

                new Reference(
                    "Microsoft",
                    "2023",
                    "Cryptographic Signatures",
                    null,
                    "https://learn.microsoft.com/en-us/dotnet/standard/security/cryptographic-signatures?fbclid=IwAR2IfRquN2HYgUXEuEX4tgAKY1T2ijqyMliYHcBJAMeAWZkdvwhC9LHsogQ"),

                new Reference(
                    "SciSharp STACK",
                    "2023",
                    "TensorFlow.NET Documentation",
                    null,
                    "https://scisharp.github.io/tensorflow-net-docs/#/"),

                //new Reference(
                //  "Hershberger, J.",
                //  "2023",
                //  "How to Block Data Exfiltration Before It Becomes a Full-Blown Breach",
                //  "Intrusion",
                //  "https://www.intrusion.com/blog/how-to-block-data-exfiltration-before-it-becomes-a-full-blown-breach/"),

                new Reference(
                    "Morzeux",
                    "2023",
                    "HttpParamsDataset",
                    "Github",
                    "https://github.com/Morzeux/HttpParamsDataset?tab=readme-ov-file"),

                new Reference(
                    "Shung, K. P.",
                    "2018",
                    "Accuracy, Precision, Recall or F1?",
                    "Medium",
                    "https://towardsdatascience.com/accuracy-precision-recall-or-f1-331fb37c5cb9"),

                new Reference(
                    "Arifin, Z.",
                    "2023",
                    "Model Training Using ML.NET and TensorFlow – A Comparison",
                    "Mitrais",
                    "https://www.mitrais.com/news-updates/model-training-using-ml-net-and-tensorflow-a-comparison/"),

                new Reference(
                    "Sangani, N. K & Zarger, H.",
                    "2017",
                    "Machine Learning in Application Security",
                    "IntechOpen",
                    "https://www.intechopen.com/chapters/55682"),
            };

            return references.OrderBy(x => x.Author).ToList();
        }
    }

    public record Reference(
        string Author, // Efternavn, Initial(er) 
        string Year,
        string Title,
        string? Publisher,
        string Link
        );
}
