using Event_Registration_System.BLL;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Event_Registration_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult RegisterUser(int userId, int eventId)
        {
            int result = clsRegistration.RegisterUser(userId, eventId);

            if (result == -1) return NotFound("Event not found.");
            if (result == -2) return BadRequest("Event is full.");
            if (result > 0) return Ok(new { Message = "Registered Successfully", RegistrationID = result });

            return StatusCode(500, "Error occurred during registration.");
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetUserRegistrations(int userId)
        {
            DataTable dt = clsRegistration.GetUserRegistrations(userId);

            var registrationsList = dt.AsEnumerable().Select(row => new {
                RegistrationID = row["RegistrationID"],
                Title = row["Title"],
                EventDate = row["EventDate"],
                RegistrationDate = row["RegistrationDate"],
                Status = row["Status"]
            }).ToList();

            return Ok(registrationsList);
        }

        [HttpDelete("cancel/{regId}")]
        public IActionResult CancelRegistration(int regId, int eventId)
        {
            if (clsRegistration.CancelRegistration(regId, eventId))
                return Ok("Registration cancelled.");

            return BadRequest("Could not cancel registration.");
        }
    }
}