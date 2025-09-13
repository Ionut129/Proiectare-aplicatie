using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromQuery] string? name)
        {
            var cine = string.IsNullOrWhiteSpace(name) ? "world" : name;
            return Ok(new { mesaj = $"Hello, {cine}!" });
        }

        [HttpGet("plain")]
        public IActionResult Plain()
        {
            return Content("Hello, world!", "text/plain");
        }
    }
}
