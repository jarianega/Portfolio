using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("project")]
    public class NolekProjectController : ControllerBase
    {
        [HttpGet("info")]
        public TextResponse InfoText()
        {
            var nolek = "I samarbejde med firmaet Nolek, som er ekspert i og totalløsningsleverandør af bl.a. tæthedsprøvning og lækagesøgning, bygger vi en applikation, som kan bruges til at registrere og indtaste oplysninger om lækagetest.\nTil højre ses et billede, vi har fået udleveret af Nolek til inspiration til UI, et arkitekturdiagram og et domænediagram for projektet.";

            var ourSubjects = "David og Mike bygger hver deres del af frontend - David en single page application og Mike en native app - med inspiration fra billedet øverst til højre.\nDesuden laver David en machine learning model, som kan forudsige risikoen for lækage på bestemte punkter på baggrund af en analyse af tidligere lækager på disse punkter.\nMike gemmer data om typiske lækagepunkter i en database.\nOlav bygger størstedelen af backenden, som bygges som microservices (herunder lækagestatus service, logging service, data back up service) vha. Docker Kubernetes.\nJeg laver en reverse proxy, som vha. machine learning evaluerer, om requests fra klienten er en evt. sikkerhedstrussel, og som - hvis requestet vurderes til ikke at være en trussel - sender requestet videre til backenden. Se mere under menupunktet Reverse proxy.";

            return new TextResponse(nolek + "\n\n" + ourSubjects);
        }

        [HttpGet("requirements")]
        public string[] Requirements()
        {
            return new string[]{"Indtastning af testresultater: Appen skal tillade brugere at indtaste “OK” eller “NOT OK” for hver lækagetest",
                "Visning af lækagepunkter: Appen skal vise et layout(f.eks.et rørsystem), der markerer potentielle lækagepunkter(svejsninger " +
                "eller andre svage punkter). Brugeren skal kunne vælge mellem forskellige layouts, der repræsentere forskellige testobjekter.",
                "Ændring af testresultater: Hvis en bruger ønsker at ændre et testresultat fra “NOT OK” til “OK”, skal han / hun give en " +
                "begrundelse for denne ændring. Systemet skal ikke tillade ændringen at blive gemt, medmindre der er givet en begrundelse.",
                "Gemme data: Alle testresultater og eventuelle ændringer skal gemmes i en database.Systemet skal gemme tidspunktet for hver " +
                "test og hver ændring.",
                "Systemet skal være et flerbrugersystem."};
        }

        [HttpGet("group-contract")]
        public TextResponse GroupContract()
        {
            return new TextResponse("Mødetider:\n" +
                "Tirsdag kl. 12\n" +
                " - Hvor er vi hver især\n" +
                " - Hvor er vi med det samlede\n" +
                " - Spørgsmål til vejledning\n\n" +
                "Fredag kl. 10\n" +
                " - Samlet status\n" +
                " - Samling af hvad vi vil vise\n" +
                " - Spørgsmål til Nolek\n\n" +
                "Forpligtigelser:\r\n" +
                " - Vi står så vidt muligt til rådighed for hinanden. Hvis man har brug for hjælp eller sparring kan man altid række ud til et andet gruppemedlem.\r\n" +
                " - Vi møder op til de aftalte tider og melder afbud hvis vi ikke kan komme.\r\n" +
                " - Vi siger til de andre medlemmer hvis vi er ved at falde for langt bagud.\r\n" +
                " - Vi tager ansvar for vores egne dele af projektet og gør den bedste indsats vi kan.\r\n" +
                " - Der skal være plads til, at man arbejder på selvvalgte tidspunkter, udover de aftale mødetider.\r\n" +
                " - Der skal være plads til sygdom mm. uden at man skal have dårlig samvittighed.\r\nDet skal være okay at spørge ind til de andres fremgang.");
        }

        [HttpGet("reverse-proxy")]
        public TextResponse ReverseProxy()
        {
            return new TextResponse("En reverse proxy er en type Web Application Firewall (WAF), dvs. en firewall på applikationslaget. Den filterer således på applikationsprotokoller og data på applikationslaget. Hvor traditionelle firewalls sikrer applikationer mod internettet som sådan, sikrer WAFs applikationer, som netop interagerer med internettet.\nDen kaldes en reverse proxy, fordi den sidder foran backend (og/el. frontend) serveren og beskytter denne mod indgående trafik (modsat en forward proxy, som sidder foran klienten og derved er en sikkerhedsforanstaltning rettet mod klientens udgående trafik).\nDen fungerer som en 'mellemmand' mellem klienten og serveren eller en 'dørmand' for serveren. Den modtager requests fra klienten, åbner en ny forbindelse til serveren, hvortil den sender al informationen fra klienten (evt. med modificeringer som tilføjede headers el.lign.). Efterfølgende sender den responset fra serveren videre til klienten via den forbindelse, som proxyen har til klienten. Således håndterer proxyen requests på vejne af serveren og sørger bl.a. for sikkerhed ved at skærme serverne for direkte adgang til internettet.\nEn reverse proxy kan have mange formål, herunder service gatekeeping, load balancing, SSL termingering, URL rewriting og sikkerhed. Sidstnævnte er det eneste formål med den reverse proxy, jeg laver.\n\nMin reverse proxy er lavet i Microsofts YARP (Yet Another Reverse Proxy) og understøtter HTTP-protokollen (HTTP/2). Vha. en machine learning model - lavet i Microsofts ML.NET - filtrerer den ondsindede HTTP requests fra. Dette gør den ved at analysere alle brugerinput i HTTP requests med henblik på at afgøre, om de er et forsøg på en eller flere af følgende:\n- SQL injection,\n- XSS,\n- Path traversal,\n- Command injection.\nDen gemmer brugerinputtet fra indkommende HTTP requests sammen med hvordan ML modellen har vurderet kaldene i en tekstfil, således at ML modellen har yderligere træningsdata og derved kan trænes til at blive endnu mere præcis for netop denne applikation. Desuden logges ondsindede brugerinput som en del af sikkerheds-'pakken'."
                );
        }
    }
}

public record TextResponse(string Text);