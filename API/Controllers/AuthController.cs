using Microsoft.AspNetCore.Mvc;
using API.Interfaces;
using API.Models;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IpersonService _personService;
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IpersonService personService, IAuthService authService, ILogger<AuthController> logger)
        {
            _personService = personService;
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("Login attempt received for user: {UserName}", request?.UserName);

            if (request == null || string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Password))
            {
                _logger.LogWarning("Login failed: Missing credentials.");
                return BadRequest("יש להזין שם משתמש וסיסמה");
            }

            var token = await _personService.LoginAsync(request.UserName, request.Password);

            if (token == null)
            {
                _logger.LogWarning("Login failed: Invalid credentials for user: {UserName}", request.UserName);
                return Unauthorized(new { message = "שם משתמש או סיסמה שגויים" });
            }

            _logger.LogInformation("User {UserName} logged in successfully.", request.UserName);

            return Ok(new { token = token });
        }
    }

    public class LoginRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}