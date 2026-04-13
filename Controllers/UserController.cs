using Microsoft.AspNetCore.Mvc;
using Event_Registration_System.BLL;

namespace Event_Registration_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult Register([FromBody] UserRegistrationDTO userDTO)
        {
            if (string.IsNullOrEmpty(userDTO.Email) || string.IsNullOrEmpty(userDTO.Password))
                return BadRequest("Email and Password are required.");

            clsUser newUser = new clsUser();
            newUser.FullName = userDTO.FullName;
            newUser.Email = userDTO.Email;
            newUser.Password = userDTO.Password; 
            newUser.Role = "User";

            if (newUser.Save())
                return Ok(new { Message = "User registered successfully", UserID = newUser.UserID });

            return StatusCode(500, "Error occurred while saving user.");
        }
    }
}