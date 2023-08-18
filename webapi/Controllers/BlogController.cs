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
                "18/8-2023",
                "Første post"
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
    string Text);