using Microsoft.AspNetCore.Mvc;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login()
        {
            return Ok("Login correcto");
        }
    }
}