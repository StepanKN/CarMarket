using CarMarket.Domains.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarMarket.Api.Controller
{
    [Route("api/session")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BusinessLogic.BusinessLogic _bl = new();

        [HttpPost("auth")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] UserAuthDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _bl.GetAuthActions().LoginActionFlow(dto);

            if (!result.IsSuccess)
                return Unauthorized(new { message = result.Message });

            return Ok(new { token = result.Message, userId = result.Id });
        }

        [HttpGet("status")]
        [Authorize]
        public IActionResult Status()
        {
            var name = User.Identity?.Name ?? "unknown";
            var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;
            return Ok(new { user = name, role, authenticated = true });
        }
    }
}
