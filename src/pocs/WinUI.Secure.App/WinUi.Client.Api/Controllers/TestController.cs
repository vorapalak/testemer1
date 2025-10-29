using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace WinUi.Client.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        public TestController()
        {

        }

        [HttpGet]
        [Produces(typeof(string))]
        [ProducesResponseType(200)]
        public IActionResult Get()
        {
            var model = new { Name = "Mukesh", City = "Hyderabad", Age = 40 };
            return Ok(JsonSerializer.Serialize(model));
        }
    }
}
