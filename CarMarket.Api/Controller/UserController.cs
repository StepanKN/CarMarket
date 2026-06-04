using CarMarket.Domains.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarMarket.Api.Controller
{
    [Route("api/users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly BusinessLogic.BusinessLogic _bl = new();

        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _bl.GetUserActions().GetAllUsers();
            return Ok(users);
        }

        [HttpPut("{id}/role")]
        public IActionResult ChangeRole(int id, [FromBody] UserRoleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _bl.GetUserActions().ChangeUserRole(id, dto);

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
