using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("blog")]
    public class BlogController : ControllerBase
    {
        [HttpGet("posts")]
        public List<BlogPost> GetBlogPosts()
        {
            var septemberFifteen2 = new BlogPost(
                "15/9-2023",
                "Jeg har foreløbigt fået et ASP.NET Core projekt op at køre med YARP og ML.NET. " +
                "Indtil videre virker det i overensstemmelse med Microsofts tutorials, dvs. YARP-projektet redirecter til example.com og ML.NET " +
                "machine learning modellen evaluerer, hvorvidt en restaurantanmeldelse er positiv/negativ på baggrund af Microsofts testdata.\n" +
                "Næste skridt er at prøve at få en eller flere ML modeller til at virke med data, jeg finder på nettet. Dette bliver nok et større arbejde. " +
                "Forhåbentlig kan jeg finde data, som kan bruges til at skabe modeller, der afgør om forskellige typer af brugerinput fra " +
                "requests er 'ufarlige'. Evt. andre ting som anomaly detection af antal af request el.lign.",
                new[] { "ML.NET", "YARP" });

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
                "Jeg tager derfor fra nu af udgangspunkt i noget mere konkret, dvs. jeg vil forsøge at lave en prototype i ML.NET og en prototype i YARP, evt. koblet sammen fra starten af, evt. koble dem sammen senere.",
                new[] { "React", "ASP.NET Core", "ML.NET", "YARP" });

            return new List<BlogPost>
            {
                septemberFifteen2,
                septemberFifteen1,
                septemberFour
            };
        }
    }
}

public record BlogPost(
    string Date,
    string Text,
    string[] Tags);