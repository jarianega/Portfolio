using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("subjects")]
    public class SubjectsController : Controller
    {
        [HttpGet("software-security")]
        public TextResponse SoftwareSecurity()
        {
            return new TextResponse("Til højre ses en oversigt over typiske trusler/sårbarheder i webapplikationer og en række sikkerhedsforanstaltninger til at mindske risiciene. Her følger en kort forklaring af trusler og sikkerhedsforanstaltninger:" +

                "\n- Injections: Princippet er det samme hvad enten det er SQL, NoSQL, OS kommandoer eller XML. En ondsindet aktør får vha. injection af enten SQL (eller et andet database interaktionssprog), OS kommando, XML manipulerende kommandoer eller cmd sti adgang til uautoriseret data, til at manipulere data i databasen, til at installere malware eller lignende. Cross-site scripting (XXS) adskiller sig dog ved at være client-side injection og bruges typisk til at redirecte en bruger til en ondsindet side, session hijacking eller lignende. Angrebsfladen er alle datarelaterede inputs (eks. cookies, web forms, brugerinputs fra HTTP posts), som bruges i en eller anden form for databaseinteraktion, interaktion med filsystemet, OS kommando eller servermappe. Desuden inputs som gives direkte tilbage i HTTP responset enten med det samme eller senere." +
                "\n\tSikkerhedsforanstaltninger er parameterized inputs, escaping, sanitizing og encoding af input og allow list. Desuden er content-security og same-origin (CORS) foranstaltninger mod XSS. Specifikt for ASP.NET Core er Entity Framework til interaktion med SQL databaser (ORM), indbygget parameterized inputs, escaping, features til sanitizing, encoding og content-security og same-origin policies mv." +

                "\n- SSRF/CSRF: Server-side request forgery (SSRF) henter data fra en brugerdefineret URL uden at validere denne, mens cross-site requesy forgery (CRSF) er client-side og snyder bruger til at udføre en utilsigtet handling - det kræver forudsigelige parametre og en bruger med en aktiv session." +
                "\n\tSikkerhedsforanstaltninger er brug af CRSF token og SameSite cookies, deny by default og allow list." +

                "\n- Malware: Indtrængende software bevidst designet til at udrette skade, paraplybegreb for en række trusler som vira, spyware, adware, ransomware, orme mv. Kan komme ind i et netværk bl.a. via filer overført via HTTP." +
                "\n\tSikkerhedsforanstaltninger er antivirus (eller virus scanner af filen). ASP.NET Core overfører filer vha. IFormFile, som bl.a. midlertidigt gemmer store filer uden for applikationen, mens deres sikkerhed afgøres - eks. ved brug af virus scanner." +

                "\n- Denial of Service (DoS): En ondsindet aktør overbelaster med vilje en server ved gentagne gange at requeste den samme ressource (el.lign.) for at få serveren til at gå ned eller være så meget på overarbejde, at ingen andre kan komme i kontakt med den. DDoS står for Distributed Denial of Service og er Denial of Service udført med flere maskiner (med forskellige IP-adresser, hvilket gør det sværere at afværge på netværkslaget)." +
                "\n\tSikkerhedsforanstaltninger er rate limiting og logging - det er i det hele taget en god idé at monitorere adfærd, eks. også alt der har med authentication at gøre." +

                "\n- MitM: En tredjepart opfanger eller afskærer trafik mellem en webserver og en klient og udgiver sig for at være webserveren for at fange data, typisk i et åbent WiFi netværk." +
                "\n\tMed HTTPS bruges SSL/TLS kryptering, hvilket sikrer, at requestet indhold ikke kan tilgås af tredjepart.");
        }

        [HttpGet("machine-learning")]
        public TextResponse MachineLearning()
        {
            return new TextResponse("En machine learning model bliver til ved at træne en algoritme på et datasæt. Datasættet består typisk af en række features (input parametre), hvis værdier ML modellen bruger til at afgøre label (outputtet). Features kan være kvalitative - dvs. kategorisk data med et finit antal kategorier enten med eller uden iboende orden - eller kvantitative - dvs. numerisk værdisat enten i hele tal eller kontinuerligt." +
                "\nMachine learning kan opdeles i supervised learning og unsupervised learning (der findes en række andre typer eks. reinforcement learning, men det ligger uden for dette valgfags omfang)." +
                "\nSupervised learning bruger data, hvor træningsdataen er såkaldt 'labeled', dvs. hvor træningsdataen indeholder outputtet for hvert input. Således lærer ML modellen at forudsige labels på baggrund af, hvad outputtet for et bestemt input er i trænignsdataen. Outputs kan være enten en klassifikation - dvs. en forudsigelse af, hvilken klasse et bestemt input tilhører - eller regression - dvs. en forudsigelse af en talværdi for et bestemt input. Unsupervised learning gør modsat supervised learning brug af data, som er 'unlabeled' og modellen trænes til at genkende mønstre i selve dataen, eksempelvis grupper af inputs, som minder om hinanden." +
                "\nDer findes en lang række algoritmer, som bruges til at træne en machine learning model til at kunne forudsige outputs eller mønstre for inputs til modellen. Til højre ses en oversigt over forskellige typer algoritmer og hvilken type machine learning, de typisk bruges til at træne. Neural netværk adskiller sig ved som en del af træningen selv at kunne inferere features og ved at kunne bruges til stort set alle former for machine learning.\nDesuden ses en oversigt over ML.NET 'tasks' og hvilken type machine learning, de bruges til at træne. I ML.NET vælges en task med udgangspunkt i, hvilket problem, man ønsker at løse med machine learning. For hver af disse tasks, findes en rækker 'trainers'. Trainers svarer til algoritmer og er task-specifikke. Binary classification har eksempelvis (bl.a.) følgende trainers: SdcaNonCalibratedBinaryTrainer, som bruger en SDCA-metode - alt efter valg af loss-metode implementerer den en SVM eller logistisk regression algoritme, FastForestBinaryTrainer, som bruger et ensemble af beslutningstræer og LinearSvmTrainer, som bruger en SVM-algoritme.");
        }
    }
}
