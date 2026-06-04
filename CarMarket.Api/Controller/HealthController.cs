using Microsoft.AspNetCore.Mvc;

namespace CarMarket.Api.Controller
{
    [Route("api/health")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok(new { status = "ok", timestamp = DateTime.UtcNow });
        }
    }
}
