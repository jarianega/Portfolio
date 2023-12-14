using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[Route("blog")]
public class BlogController : ControllerBase
{
    [HttpGet("posts")]
    public List<BlogPost> GetBlogPosts()
    {
        var decemberEight = new BlogPost(
            "8/12-2023",
            "Det er naturligvis i sidste ende en lille del af den overordnede applikationssikkerhed, som en reverse proxy kan stå for. Andre sikkerhedsforanstaltninger, som man altid burde have - i proxyen og i applikationen er authentication, logging, retningslinjer for kodeord, hvordan man gemmer data, hyppig opdatering af frameworks og tredjepartbiblioteker mv. Desuden har det datasæt, jeg har brugt til at træne min ML model, 'begrænset' mig til at tjekke for SQL injections, XSS, path traversal og OS command injection. Det ville være fordelagtigt også at tjekke for NoSQL, XXE mv. i samme ML model. Desuden kunne man med fordel lave et seperat tjek af eventuelle cookies, der sendes med i HTTP requestet (vores applikationer gør ikke brug af cookies).",
            new[] { "Softwaresikkerhed" });

        var decemberSeven = new BlogPost(
            "7/12-2023",
            "Andre mulige ML modeller, som man også kunne have implementeret som en del af en reverse proxy til sikkerhedstjek af brugerinput: en anomaly detection model til tjek af DDoS-angreb, en anomaly detection model eller en binær klassifikationsmodel til scanning af uploadede filer og/eller afgørelse af, hvorvidt filerne ser ondsinede ud (dvs. er malware).Se evt. tegning under menupunktet Reverse proxy.",
            new[] { "ML model anomaly detection", "ML model malware" });

        var decemberFive = new BlogPost(
            "5/12-2023",
            "Nedenfor ses et udskriv af mine eksperimenter med ML.NET:\n\nSDCA metrics:\r\nAccuracy: 0,9971144597627445\r\nAUC: 0,9992827028619737\r\nAUCPR: 0,9991299813584893\r\nF1-score: 0,9960954446854664\r\n\r\nFast forest metrics:\r\nAccuracy: 0,9963129208079513\r\nAUC: 0,9981539952800703\r\nAUCPR: 0,9983116812159427\r\nF1-score: 0,9950075971347949\r\n\r\nSVM metrics:\r\nAccuracy: 0,37079192048733567\r\nAUC: 0,9868407588237076\r\nAUCPR: 0,9840762016026268\r\nF1-score: 0,540989357969828\r\n\r\nSVM w/ cross validation metrics:\r\nAccuracy: 0,37079192048733567\r\nAUC: 0,9836132521527451\r\nAUCPR: 0,9812981695741656\r\nF1-score: 0,540989357969828\r\n\r\nPrediction (is malicious) from chosen model: False with input sample: Payload = \"some text from HTTP request\" and Length = \"27\"\r\n\r\n100 rows:\r\nAccuracy: 0,6303302340493748\r\nAUC: 0,9874364055260376\r\nF1-score: 0,772763106030745\r\n\r\n1000 rows:\r\nAccuracy: 0,7072779737095223\r\nAUC: 0,9927936014785088\r\nF1-score: 0,8104235880398671\r\n\r\n10000 rows:\r\nAccuracy: 0,9791599871753768\r\nAUC: 0,9988563827481046\r\nF1-score: 0,9836065573770492\r\n\r\n20000 rows:\r\nAccuracy: 0,9831676819493428\r\nAUC: 0,9998326075488086\r\nF1-score: 0,9867507886435332\r\n\r\n31067 rows:\r\nAccuracy: 0,9961526130169926\r\nAUC: 0,9999336051009182\r\nF1-score: 0,996911196911197\r\n\r\nAutoML\r\nTrial 0 finished training in 18903ms with pipeline Unknown=>FastTreeBinary\r\nTrial 1 finished training in 20698ms with pipeline Unknown=>FastForestBinary\r\nMetrics Trial 0: 0,9531605884310492\r\nMetrics Trial 1: 0,9530640319470619\n\nJeg ville have lavet et neural netværk i ML.NET ved brug af TensorFlow.NET (integration med TensorFlow til ML.NET), men teknologien er ikke moden - det er svært at finde ordentlig dokumentation, tutorials og lign., så jeg kunne ikke få data strukturen til at blive korrekt og måtte derfor opgive.",
            new[] { "Machine learning", "ML.NET", "ML.NET eksperimenter" });

        var novemberTwentyeight = new BlogPost(
            "28/11-2023",
            "Som del af teoretisk grundlag, prøver jeg selv at træne modeller vha. ML.NET uden AutoML. Desuden afprøver jeg samme model med forskellig mængde data, og så forsøger jeg mig med evaluering på en AutoML model for at få større indblik i, hvordan denne træner.",
            new[] { "Machine learning", "ML.NET", "ML.NET eksperimenter" });

        var novemberTwentyfour2 = new BlogPost(
            "24/11-2023",
            "Vi har i dag fremlagt vores endelige produkt og lidt om vores proces(ser) for Nolek. Som der står i blog posten umiddelbart nedenfor, virker det kun delvist i praksis, men ellers er vi nået godt i mål med et fælles produkt, og med at koble det hele sammen. Nolek gav feedback på vores præsentation og gode råd til eksamen, hvilket var en god hjælp og en rigtig god afslutning på samarbejdet med Nolek (og hinanden).",
            new[] { "Nolek", "Projektgruppe" });

        var novemberTwentyfour1 = new BlogPost(
            "24/11-2023",
            "Jeg har installeret NuGet-pakken i API gatewayen og testet det lokalt. Det virker lokalt (først kun med GET men nu også med POST), men vi har haft mange problemer med at få det til at virke i produktion. Nogle kald kommer stadig ikke korrekt igennem - bl.a. pga. CORS, hvilket vi ikke umiddelbart har kunnet løse.",
            new[] { "YARP", "Projektgruppe" });

        var novemberForteen = new BlogPost(
            "14/11-2023",
            "Jeg har publishet min reverse proxy vha. Azure og afprøvet sammen med David, at den forwarder requests korrekt. Jeg mangler stadig, at installere NuGet-pakken, som skal tjekke for private key'en, i API gatewayen. Dette er næste skridt og at få det testet lokalt.",
            new[] { "YARP" });

        var novemberNine = new BlogPost(
            "9/11-2023",
            "Hvert input bliver nu evalueret løbende, efterhånden som data extractors'ne henter request URL, headers og body ud som strings. Dette skyldes, at jeg har gjort brug af IEnumerables frem for arrays og af yield return i data extractors'ne i stedet for return.",
            new[] { "Klargøring af data" });

        var novemberEight = new BlogPost(
            "8/11-2023",
            "Jeg har færddiggjort mine JSON og XML data extractors. De henter begge property name og property value ud som strings fra alle properties i HTTP body'et. Desuden henter XML extractoren også attributes ud som strings. Alle disse strings evalueres efterfølgende af ML modellen.",
            new[] { "Klargøring af data" });

        var novemberSix2 = new BlogPost(
            "6/11-2023",
            "Jeg har lavet to unittests til at tjekke, om mine public/private key signatur middlewares kalder next(), hvis nøglerne passer og ikke gør, hvis nøglerne ikke passer, og de parser. Jeg testede desuden flowet manuelt, og her viste det sig, at min ML model blokerer alle JavaScript-inputs. Jeg har derfor (foreløbigt) lavet en headers whitelist (indeholdende headers: \"accept\", \"accept-encoding\", \"accept-language\", \"content-length\", \"content-type\", \"user-agent\", \":path\", \"sec-fetch-dest\").\nDette er helt klart ikke den bedste løsning, f.eks. bør \"user-agent\"-headeren ikke være white listed, da value'en nogle gange bruges eksplicit i applikationen (til at tjekke f.eks. at tilpasse responset til typen af device, som requestet kommer fra). Der findes en komplet liste med mulige user-agent values (https://www.useragentstring.com/pages/useragentstring.php), som evt. kunne bruges til i stedet at whiteliste user-agent header values.\nDet bliver dog måske lidt omfattende at tjekke alle mulige header values for hver whitelisted header, og jeg holder derfor (foreløbigt) fast ved blot at whiteliste en række headers.",
            new[] { "YARP" });

        var novemberSix1 = new BlogPost(
            "6/11-2023",
            "Jeg har kodet en middleware til API gatewayen og lagt den op som NuGet-pakke. Den laver en signatur ud fra dataen fra HTTP requestet (lige nu uden headers) og proxyens public key, hvilket den bruger til at tjekke, at requestet rent faktisk kommer fra proxyen med den private key, som matcher public key'en.",
            new[] { "YARP", "Middleware", "Projektgruppe" });

        var octoberTwentyfive = new BlogPost(
            "25/10-2023",
            "Vi er i fredags blevet enige om, at det er ved at være tid til at få koblet vores applikationer sammen. For mit vedkommende betyder det at få publishet min applikation og få peget min YARP middleware på backend serveren, sådan at venligsindede kald forwardes det rigtige sted hen. Da Olav har lavet en APi gateway, skal alle kald fra min reverse proxy blot sendes det ene sted hen.\nI teorien ville min reverse proxy være den eneste af vores applikationer, som har kontakt med internettet, og så ville API gateway mv. ligge skjult bag denne i et internt netværk (se det nederste billede). Alternativt - dvs. hvis API'en skal være offentlig tilgængelig - skal vi sørge for, at det kun er min proxy, som kan få lov at kalde API endpoints i gatewayen, ellers kan klienten kalde API endpointsene direkte og derved bypasse sikkerheden, som jo er pointetn med en reverse proxy. Dette kan gøres vha. et public/private key par (se øverste billede).\nFor at gøre sikkerheden uafhængig af, hvordan vi vælger at hoste vores applikationer, kræver sammenkoblingen for mit vedkommende således også en implementering af dette public/private key sikkerhedspar. Desuden vil jeg lave tests til det.",
            new[] { "YARP", "Projektgruppe" },
            new Image[] {
                new Image("network1.png", "Netværksgrænse mellem proxy og microservices"),
                new Image("network2.png", "Lokalt netværk med forskellige servere")
            });

        var octoberEleven = new BlogPost(
            "11/10-2023",
            "Efter at have forsøgt at implementere dataudtræk metoderne, er jeg endt med følgende (se billeder nedenfor). Selvom det er lidt mere hjemmestrikket, synes jeg, at det er mere simpelt og overskueligt. Tanken er, at requestet sendes til en række af IRequestTextExtractors (vha. dependency injection), og hver af dem håndterer deres del af requestet. BodyExtractoren sender body-delen videre til endnu en række af IBodyTextExtractors (også vha. dependency injection), som hver har en metode til at afgøre, om de kan håndtere body'et. Hvis de kan, kalder de ExtractBodyText-metoden, og hvis ikke, gør de ingenting.",
            new[] { "Klargøring af data", "ML model brugerinput" },
            new Image[] {
                new Image("endelig klasse.png","Endeligt pattern"),
                new Image("endelig sekvens.png","Endeligt pattern") }
            );

        var octoberNine = new BlogPost(
            "9/10-2023",
            "Efter en snak med Nolek i fredags har jeg besluttet at blande de to kodemønstre, så chain of responsibility bruges til at løbe alle de mulige inputs igennem, mens strategy pattern bruges til at vælge mellem de forskellige strategier for et bestemt input. Et udkast til dette ses nedenfor.",
            new[] { "Klargøring af data", "ML model brugerinput", "Nolek" },
            new Image[] {
                new Image("Blanding klasse.png","Chain of resposibility og strategy pattern"),
                new Image("Blanding sekvens.png","Chain of resposibility og strategy pattern") }
            );

        var octoberSix = new BlogPost(
            "6/10-2023",
            "Til at udtrække dataen fra brugerinputtet i HTTP requestet korrekt, skal der laves nogle metoder. Jeg har tænkt at løse dette vha. et kodemønster. Nedenfor ses nogle udkast til et par forskellige løsninger, nemlig chain of responsibility (de to øverste billeder - hhv. klasse- og sekvensdiagram) og strategy pattern (de to nederste).\nTanken er faldet på disse pga. behovet for at sende et request eller dele af et request igennem forskellige metoder, som håndterer requestet og dets dele forskelligt. Dels skal dele af requestet håndteres forskelligt alt efter, hvad det er for en type indhold, og dels skal alle dele af requestet håndteres før eller siden.\nI chain of responsibility er det op til hver handler at afgøre, om de kan håndtere requestet og/eller om det skal sendes videre.\nI strategy pattern kan en passende algoritme vælges på runtime.",
            new[] { "Klargøring af data", "ML model brugerinput" },
            new Image[] {
                new Image("COR klasse.png", "Strategy pattern"),
                new Image("COR sekvens.png", "Chain of resposibility"),
                new Image("strategy klasse.png", "Strategy pattern"),
                new Image("strategy sekvens.png", "Chain of responsibility") }
            );

        var octoberFive2 = new BlogPost(
            "5/10-2023",
            "Da mit datasæt består af tekststrenge (og deres længde), skal jeg udtrække tekst specifikt fra brugerinputs fra de HTTP requests, som kommer igennem min reverse proxy. Nedenfor ses et skærmbillede fra Postman, hvor jeg har forsøgt at markere de mest oplagte steder, hvorfra brugerinputtet kommer i et HTTP request - her har jeg taget et eksempel på et POST kald fra vores SurfsUp-projekt fra sidste semester. Brugerinput kan naturligvis komme ind flere steder fra (eks. via en brugerdefineret header), men jeg har valgt at fokusere på de steder, hvor det er mest oplagt, at brugerinputtet ender i databasen eller bruges aktivt i backenden.\nDet rødmarkerede på billedet er input fra URL'en: stien og query parametre, det gulmarkerede er headers fra requestet (i dette eks. tokens, content type, host mv.), og det blå repræsenterer body'en, som kan sendes som JSON og XML mv.",
            new[] { "Klargøring af data", "ML model brugerinput" },
            new Image[] {
                new Image("postman eks 1.png", "HTTP request inputs"),
                new Image("postman eks 2.png", "HTTP request headers") }
            );

        var octoberFive1 = new BlogPost(
            "5/10-2023",
            "Til at teste min applikation, bruger jeg frameworksne Xunit og NSubstitute. Jeg unittester min machine learning model med alle typer ondsindet input og med venligtsindet input. Desuden unittester jeg min machine learning middleware vha. NSubstitute framewoket. Til slut skal metoderne til dataudtræk unittestes. Desuden overvejer jeg at lave en integrationstest af hele flowet - både en med venligsindet brugerinput og en med ondsindet brugerinput.",
            new[] { "Testing", "ML model brugerinput", "Middleware", "Klargøring af data" });

        var septemberTwentyseven = new BlogPost(
            "27/9-2023",
            "Jeg startede på en prototype i YARP og ML.NET som en form for proof of concept med tanke på, at prototypen skulle være en throwaway prototype. Den har imidlertid udviklet sig i retning af en evolutionary prototype, og jeg synes egentlig, det giver mening at holde fast i brugen af YARP og ML.NET også til det endelige produkt. Derfor har jeg lagt mig fast på at lave prototypen som en evolutionary prototype frem for en throwaway.",
            new[] { "Prototype" });

        var septemberTwentysix = new BlogPost(
            "26/9-2023",
            "Jeg havde egentlig en forestilling om, at jeg disse uger skulle have skabt et overordnet overblik over typer af angreb og hvordan jeg ville tjekke for dem med forskellige ML modeller ved at prøve nogle forskellige ting af. Det var nok lidt ambitiøst at nå mere end én model i ét 'sprint', og jeg er i stedet endt med at fokusere på ML modellen for brugerinput for nu. Jeg har for denne færdiggjort et helt 'flow' som et proof of concept. Med 'flow' skal forstås alle 'horisontale' trin i et tjek af et HTTP request fra requestet modtages til det sendes videre til den ønskede destination (se tegningen nedenfor) - eller logges. Logging tilføjer jeg dog først senere.\nNye mål for disse uger er således at få et 'proof of concept flow' til at virke korrekt fra requestet modtages til det sendes videre (med vilkårligt venligsindet brugerinput).\nNæste skridt herefter er at udvide fra proof of concept til hele applikationen - dvs. få struktureret dataudtrækningen af brugerinputtet - og skrive tests, så jeg kan sikre mig, at det hele virker korrekt.",
            new[] { "Læringsplaner", "Proof of concept", "ML model brugerinput" },
            new Image[] {
                new Image("Proof of concept.png", "Proof of concept") }
            );

        var septemberTwentyone = new BlogPost(
            "21/9-2023",
            "Jeg har fundet et datasæt på nettet, som jeg har trænet en machine learning model på baggrund af. Datasættet indeholder 31.068 rækker (og fylder knapt 2 MB), hvoraf 11.767 er 'ondsindede'. Billedet nedenfor er et udsnit af datasættet, hvor jeg har forsøgt at markere features (det gul- og grænmarkerede) og label (den røde cirkel). Features er inputtet til machine learning modellen - her teksten fra brugerinputtet/payloadet og længden på payloadet - mens label er det forventede (eller ønskede) resultat - her \"norm\" eller \"anom\". Den pink parantes er et andet label brugt i datasættet til at afgøre, hvilken type trussel, teksten eventuelt er. Jeg bruger ikke dette labal, da jeg laver en binær klassifikationsmodel.\nJeg har valgt binær klassifikation til min model, fordi jeg blot er interesseret i, om brugerinputtet fra requestet er ondsindet eller ej, og dermed om det skal sendes videre til backend serveren eller ej. Med labeled data som dette, er min machine learning model trænet vha. supervised learning.",
            new[] { "Dataindsamling", "Features", "Label", "Supervised learning", "ML model brugerinput" },
            new Image[]
            {
                new Image("data.png", "Data udsnit")
            });

        var septemberFifteen2 = new BlogPost(
            "15/9-2023",
            "Jeg har foreløbigt fået et ASP.NET Core projekt op at køre med en YARP middleware og en ML.NET machine learning model. Indtil videre virker det i overensstemmelse med Microsofts tutorials, dvs. YARP-middlewaren redirecter til example.com og ML.NET machine learning modellen evaluerer, hvorvidt en restaurantanmeldelse er positiv/negativ på baggrund af Microsofts testdata.\nNæste skridt er at prøve at få en eller flere ML modeller til at virke med data, jeg finder på nettet. Dette bliver nok et større arbejde. Forhåbentlig kan jeg finde data, som kan bruges til at skabe modeller, der afgør om forskellige typer af brugerinput fra requests er 'ufarlige'. Evt. andre ting som anomaly detection af antal af request el.lign.",
            new[] { "ML.NET", "YARP", "ASP.NET Core", "ML model brugerinput", "ML model anomaly detection" });

        var septemberFifteen1 = new BlogPost(
            "15/9-2023",
            "Vi har i dag haft andet møde med Nolek dette semester. Jeg var syg til første møde (8/9), så det er første gang, jeg var med dette semester. Min gruppe havde dog været sød at optage sidste møde, så jeg fik alle informationer med alligevel.\nIndtil videre arbejder vi meget hver for sig og er stadig i gang med at orientere os inden for vores respektive emner. Jeg er lidt bagud ift. min egen plan pga. sygdom (se næste post for mere info). Dog har vi fået skabt nogle fælles rammer, bl.a. i form af et fælles SCRUM-board og en gruppekontrakt (se under Projekt i samarbejde med Nolek).",
            new[] { "Nolek", "Projektgruppe" });

        var septemberFour = new BlogPost(
            "4/9-2023",
            "Jeg besluttede mig for at bygge porteføljen som en fullstack applikation med en frontend i react og en backend i ASP.NET Core. Så kan jeg øve mig lidt i begge frameworks og afprøve det at hoste begge dele.\nIndtil videre hardcoder jeg blot indholdet i backenden, så kan jeg senere sætte en database op, hvis det bliver relevant, evt. med en adminbruger. Indtil videre har jeg brugt en del tid på dette, da det er første gang, jeg prøver kræfter med at publishe, og jeg mangler stadig at tilføje et par ting.\nDesuden har det været sværere at danne overblik over især machine learning faget, end jeg havde forventet. Jeg tager derfor fra nu af udgangspunkt i noget mere konkret, dvs. jeg vil forsøge at lave en prototype i ML.NET og en prototype i YARP, evt. koblet sammen fra starten af, evt. koble dem sammen senere.\nML.NET er Microsofts open source cross-platform machine learning framework til at skabe og træne egne machine learning modeller inden for .NET platformen.\nYARP står for Yet Another Reverse Proxy og er et Microsoft bibliotek bygget i .NET, som kan hjælpe med at skabe reverse proxy servere.",
            new[] { "React", "ASP.NET Core", "Prototype", "ML.NET", "YARP" });

        return new List<BlogPost>
        {
            decemberEight,
            decemberSeven,
            decemberFive,
            novemberTwentyeight,
            novemberTwentyfour2,
            novemberTwentyfour1,
            novemberForteen,
            novemberNine,
            novemberEight,
            novemberSix2,
            novemberSix1,
            octoberTwentyfive,
            octoberEleven,
            octoberNine,
            octoberSix,
            octoberFive2,
            octoberFive1,
            septemberTwentyseven,
            septemberTwentysix,
            septemberTwentyone,
            septemberFifteen2,
            septemberFifteen1,
            septemberFour
        };
    }
}

public record BlogPost(
string Date,
string Text,
string[] Tags,
Image[]? Images = default);

public record Image(
    string RelativePath,
    string Title);

// new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "image.png"))), "Title");