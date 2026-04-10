using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HelloWorldController : ControllerBase
    {
        
        [HttpGet]
        public string Get()
        {
            return "Hello, World!";
        }
    }
}
