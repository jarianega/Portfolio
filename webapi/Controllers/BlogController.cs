using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("blog")]
    public class BlogController : ControllerBase
    {
        [HttpGet("posts")]
        public List<BlogPost> GetBlogPosts()
        {
            var first = new BlogPost(
                "04/9-2023",
                "Jeg besluttede mig for at lave en fullstack applikation med en frontend i react og en backend i ASP.NET Core.\n" +
                "Så kan jeg øve mig lidt i begge frameworks og afprøve det at hoste begge dele.\n" +
                "Indtil videre hardcoder jeg blot indholdet i backenden, så kan jeg senere sætte en database op, evt. med en adminbruger.\n" +
                "Indtil videre har jeg brugt en del tid på dette, da det er første gang, jeg prøver kræfter med at publishe, og jeg mangler stadig at tilføje et par ting.\n" +
                "Desuden har det været sværere at danne overblik over især machine learning faget, end jeg havde forventet.\n" +
                "Jeg tager derfor fra nu af udgangspunkt i noget mere konkret, dvs. jeg vil forsøge at lave en prototype i ML.NET og en prototype i YARP, evt. koblet sammen fra starten af, evt. koble dem sammen senere.",
                new[] {"React", "ASP.NET Core", "ML.NET", "YARP"} 
                );

            return new List<BlogPost>
            {
                first
            };
        }
    }
}

public record BlogPost(
    string Date,
    string Text,
    string[] Tags);