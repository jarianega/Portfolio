using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("project")]
    public class NolekProjectController : ControllerBase
    {
        [HttpGet("info")]
        public TextResponse InfoText()
        {
            return new TextResponse("I samarbejde med firmaet Nolek, som er ekspert i og totalløsningsleverandør af bl.a. tæthedsprøvning og lækagesøgning, bygger vi en applikation, som kan bruges til at registrere og indtaste oplysninger om lækagetest.");
        }

        [HttpGet("requirements")]
        public TextResponse Requirements()
        {
            return new TextResponse("Krav:\n" +
                "Indtastning af testresultater: Appen skal tillade brugere at indtaste “OK” eller “NOT OK” for hver lækagetest.\n" +
                "Visning af lækagepunkter: Appen skal vise et layout(f.eks.et rørsystem), der markerer potentielle lækagepunkter(svejsninger eller andre svage punkter). Brugeren skal kunne vælge mellem forskellige layouts, der repræsentere forskellige testobjekter.\n" +
                "Ændring af testresultater: Hvis en bruger ønsker at ændre et testresultat fra “NOT OK” til “OK”, skal han / hun give en begrundelse for denne ændring. Systemet skal ikke tillade ændringen at blive gemt, medmindre der er givet en begrundelse.\n" +
                "Gemme data: Alle testresultater og eventuelle ændringer skal gemmes i en database.Systemet skal gemme tidspunktet for hver test og hver ændring.\n" +
                "Systemet skal være et flerbrugersystem.\n");
        }

        [HttpGet("frontend")]
        public TextResponse Frontend()
        {
            return new TextResponse("David:\n" +
                "Machine Learning -> logistisk regression/ neuralt netværk til forudsigelse af risikoen for lækage, gennem analyse af tidligere sniffing points og lækager.\n" +
                "Single page application eller appudvikling(afhængigt af en snak med jer om krav til systemet ift.administration)\n" +
                "Mike:\n" +
                "Appudvikling og databaser - udvikling af android app i Java eller Kotlin, med tilhørende SQL database (databasedelen er stadig ved at blive udtænkt)\n");
        }

        [HttpGet("reverse-proxy")]
        public TextResponse ReverseProxy()
        {
            return new TextResponse("Julie:\n" +
                "Machine Learning og IT sikkerhed - forudsigelse af potentielle sikkerhedstrusler.\n" +
                "Status: stadig i gang med at danne overblik\n" +
                "Delmål: prototype i YARP og ML.NET\n");
        }

        [HttpGet("backend")]
        public TextResponse Backend()
        {
            return new TextResponse("Olav: Microservices og Docker / Kubernetes - lækagestatus service, logging service, data back up service, evt. andre services afhængigt af tid.\n" +
                "Her ligger også Davids ML del og Mikes databasedel\n");
        }
    }
}

public record TextResponse(string Text);