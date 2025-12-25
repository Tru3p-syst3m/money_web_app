using Microsoft.IdentityModel.Tokens;
using MoneyApp.Models;
using MoneyApp.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace MoneyApp.Service
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly UserService _userService;

        public AuthService(IConfiguration configuration, UserService userService)
        {
            _configuration = configuration;
            _userService = userService;
        }

        public async Task<string> AuthenticateAsync(string email, string password)
        {
            try
            {
                var user = await _userService.GetUserByEmailAsync(email);
                if (user == null || !PasswordService.VerifyPassword(password, user.PasswordHash))
                {
                    return null;
                }

                return GenerateToken(user);
            }
            catch
            {
                return null;
            }
        }

        public async Task<User> RegisterAsync(User user, string password)
        {
            if (await _userService.UserExistsAsync(user.Email))
            {
                throw new Exception("User already exists");
            }

            user.PasswordHash = PasswordService.HashPassword(password);
            return await _userService.CreateUserAsync(user);
        }

        private string GenerateToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(_configuration["Jwt:ExpireHours"] ?? "24")),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
