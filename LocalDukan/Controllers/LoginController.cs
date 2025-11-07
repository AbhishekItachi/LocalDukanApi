using Microsoft.AspNetCore.Mvc;
using LocalDukan.Application.Dto.Request;
using LocalDukan.Application.Behaviours;

namespace LocalDukan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : BaseApiController
    {
        // Will inject ILoginService later
        // private readonly ILoginService _loginService;

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UsernameOrEmail))
            {
                return BadRequest("Username/Email is required");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Password is required");
            }

            if (!LoginValidations.LoginIdentifier.IsMatch(request.UsernameOrEmail))
            {
                return BadRequest("Invalid username/email format");
            }

            // Service layer call will be added later
            // var result = await _loginService.ValidateLoginAsync(request);

            // Temporary response
            return Ok(new { message = "Login validation will be implemented" });
        }
    }
}