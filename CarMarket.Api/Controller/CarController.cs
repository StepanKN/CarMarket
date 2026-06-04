using CarMarket.Domains.Models.Car;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarMarket.Api.Controller
{
    [Route("api/car")]
    [ApiController]
    [Authorize]
    public class CarController : ControllerBase
    {
        private readonly BusinessLogic.BusinessLogic _bl = new();

        [HttpGet("getAll")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var cars = _bl.GetCarActions().GetAllCars();
            return Ok(cars);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var car = _bl.GetCarActions().GetCarById(id);
            if (car == null)
                return NotFound(new { message = $"Car with id {id} not found." });

            return Ok(car);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Create([FromBody] CarCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var result = _bl.GetCarActions().CreateCar(dto, userId);

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message, id = result.Id });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Update(int id, [FromBody] CarCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _bl.GetCarActions().UpdateCar(id, dto);

            if (!result.IsSuccess)
                return NotFound(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var result = _bl.GetCarActions().DeleteCar(id);

            if (!result.IsSuccess)
                return NotFound(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
