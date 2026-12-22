using Microsoft.AspNetCore.Mvc;

namespace mvc_structure.Controllers
{
    public class TestController : Controller
    {
        [HttpGet] //default is (get)
        //Get => BaseURL/Test/Index
        public IActionResult Index()
        {
            ContentResult contentResult = new ContentResult()
            {
                Content = "<h1>Ahmed Shaker</h1>",
                StatusCode = 200,
                ContentType = "text/html"
            };
            return contentResult;
        }
    }
}
