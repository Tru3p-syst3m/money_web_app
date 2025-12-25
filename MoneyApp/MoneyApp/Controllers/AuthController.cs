using Microsoft.AspNetCore.Mvc;
using MoneyApp.Models;
using MoneyApp.Service;

namespace MoneyApp.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<string>> Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var user = new User
                {
                    Email = model.Email,
                    Username = model.Username
                };

                var createdUser = await _authService.RegisterAsync(user, model.Password);
                var token = await _authService.AuthenticateAsync(model.Email, model.Password);

                return Ok(new { Token = token, User = createdUser.Username, Message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] LoginModel model)
        {
            var token = await _authService.AuthenticateAsync(model.Email, model.Password);
            if (token == null)
            {
                return Unauthorized("Invalid email or password");
            }

            return Ok(new { Token = token, Message = "Login successful" });
        }
    }

    public class RegisterModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Username { get; set; }
    }

    public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}