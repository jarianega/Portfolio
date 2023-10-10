using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[Route("blog")]
public class BlogController : ControllerBase
{
    [HttpGet("posts")]
    public List<BlogPost> GetBlogPosts()
    {
        var imagePath = "C:\\Users\\jaga\\source\\repos\\Portfolio\\reactapp\\public\\";

        var octoberNinth = new BlogPost(
            "9/10-2023",
            "Efter en snak med Nolek i fredags har jeg besluttet at blande de to, så chain of responsibility bruges til at løbe " +
            "alle de mulige inputs igennem, mens strategy pattern bruges til at vælge mellem de forskellige strategier for et bestemt input.\n" +
            "Et udkast til dette ses også nedenfor.",
            new[] { "Klargøring af data", "Machine learning model brugerinput" },
            new Image[] {
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "Blanding klasse.png"))),"Chain of resposibility og strategy pattern"),
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "Blanding sekvens.png"))),"Chain of resposibility og strategy pattern") }
            );

        var octoberSeventh = new BlogPost(
            "7/10-2023",
            "Til at udtrække dataen, skal der laves nogle metoder. Jeg har tænkt at løse dette vha. et kodemønster. Nedenfor ses nogle udkast til et par forskellige løsninger, " +
            "nemlig chain of responsibility og strategy pattern.",
            new[] { "Klargøring af data", "Machine learning model brugerinput" },
            new Image[] {
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "COR sekvens.png"))), "Chain of resposibility"),
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "strategy sekvens.png"))), "Chain of responsibility"),
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "COR klasse.png"))), "Strategy pattern"),
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "strategy klasse.png"))), "Strategy pattern") }
            );

        var octoberFifth = new BlogPost(
            "5/10-2023",
            "Da datasættet er rene tekststrenge, skal jeg udtrække rent tekst fra de HTTP requests, som kommer igennem min reverse proxy. Nedenfor ses et billede af de mulige steder, " +
            "hvorfra brugerinputtet kommer i et HTTP request.",
            new[] { "Klargøring af data", "Machine learning model brugerinput" },
            new Image[] {
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "postman eks 2.png"))), "HTTP request inputs"),
                new Image(Convert.ToBase64String(System.IO.File.ReadAllBytes(Path.Combine(imagePath, "postman eks 3.png"))), "HTTP request headers") }
            );

        var octoberThird = new BlogPost(
            "3/10-2023",
            "Jeg har fundet et datasæt på nettet, som jeg har trænet en machine learning model på baggrund af.",
            new[] { "Dataindsamling", "Machine learning model brugerinput" });

        var septemberTwentyseven = new BlogPost(
            "27/9-2023",
            "Et par overordnede overvejelser om procesmoel og prototype:\n" +
            "Jeg arbejder cyklisk og reaearcher, udvikler og tester én ML model (dvs. færdiggør ét 'flow' fra requestet modtages til det sendes videre eller logges) " +
            "ad gangen. Således kan min viden og programmets funktionalitet løbende udvides alt efter behov og tid.\n" +
            "Jeg startede på en prototype i YARP og ML.NET som en form for proof of concept med tanke på, at prototypen skulle være en throwaway prototype. Den " +
            "har imidlertid udviklet sig i retning af en evolutionary prototype, og jeg synes egentlig, det giver mening at holde fast i brugen af YARP og ML.NET også " +
            "til det endelige produkt. Derfor har jeg lagt mig fast på at lave prototypen som en evolutionary prototype frem for en throwaway.",
            new[] { "Procesmodel", "Prototype" });

        var septemberTwentysix = new BlogPost(
            "26/9-2023",
            "Jeg havde egentlig en forestilling om, at jeg disse uger skulle have skabt et overordnet overblik over typer af angreb og " +
            "hvordan jeg ville tjekke for dem med forskellige ML modeller ved at prøve nogle forskellige ting af. Jeg er i stedet endt med at fokusere på én ML model " +
            "og har færdiggjort et helt 'flow' for en type trussel, nemlig 'farligt' brugerinput af forskellig karakter (SQL injetion, XXS og lign.). " +
            "Med 'flow' skal forstås alle trin i et tjek af et HTTP request fra requestet modtages til det sendes videre til den ønskede destination eller logges. " +
            "Jeg er nu i gang med at teste det og kan derefter arbejde videre med flere eventuelle ML modeller. Nye mål for disse uger er således at få et 'flow' til " +
            "at virke korrekt fra requestet modtages til det sendes videre. Dette inkluderer testning, logging og registrering til feedback til ML modellen.",
            new[] { "Læringsplan uge 38-39" });

        var septemberFifteen2 = new BlogPost(
            "15/9-2023",
            "Jeg har foreløbigt fået et ASP.NET Core projekt op at køre med YARP og ML.NET. " +
            "Indtil videre virker det i overensstemmelse med Microsofts tutorials, dvs. YARP-projektet redirecter til example.com og ML.NET " +
            "machine learning modellen evaluerer, hvorvidt en restaurantanmeldelse er positiv/negativ på baggrund af Microsofts testdata.\n" +
            "Næste skridt er at prøve at få en eller flere ML modeller til at virke med data, jeg finder på nettet. Dette bliver nok et større arbejde. " +
            "Forhåbentlig kan jeg finde data, som kan bruges til at skabe modeller, der afgør om forskellige typer af brugerinput fra " +
            "requests er 'ufarlige'. Evt. andre ting som anomaly detection af antal af request el.lign.",
            new[] { "ML.NET", "YARP", "ASP.NET Core" });

        var septemberFifteen1 = new BlogPost(
            "15/9-2023",
            "Vi har i dag haft andet møde med Nolek dette semester. Jeg var syg til første møde (8/9), så det er første gang, " +
            "jeg var med dette semester. Min gruppe havde dog været så sød at optage sidste møde, så jeg fik alle informationer med alligevel.\n" +
            "Indtil videre arbejder vi meget hver for sig og er stadig i gang med at orientere os inden for vores respektive emner. " +
            "Dog har vi fået skabt nogle fælles rammer, bl.a. i form af et fælles SCRUM-board og en gruppekontrakt (se under Projekt i samarbejde med Nolek).",
            new[] { "Nolek" });

        var septemberFour = new BlogPost(
            "4/9-2023",
            "Jeg besluttede mig for at lave en fullstack applikation med en frontend i react og en backend i ASP.NET Core.\n" +
            "Så kan jeg øve mig lidt i begge frameworks og afprøve det at hoste begge dele.\n" +
            "Indtil videre hardcoder jeg blot indholdet i backenden, så kan jeg senere sætte en database op, evt. med en adminbruger.\n" +
            "Indtil videre har jeg brugt en del tid på dette, da det er første gang, jeg prøver kræfter med at publishe, og jeg mangler stadig at tilføje et par ting.\n" +
            "Desuden har det været sværere at danne overblik over især machine learning faget, end jeg havde forventet.\n" +
            "Jeg tager derfor fra nu af udgangspunkt i noget mere konkret, dvs. jeg vil forsøge at lave en prototype i ML.NET og en prototype i YARP, " +
            "evt. koblet sammen fra starten af, evt. koble dem sammen senere.",
            new[] { "React", "ASP.NET Core", "ML.NET", "YARP", "Prototype" });

        return new List<BlogPost>
        {
            octoberNinth,
            octoberSeventh,
            octoberFifth,
            octoberThird,
            septemberTwentyseven,
            septemberTwentysix,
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
    string File,
    string Title);