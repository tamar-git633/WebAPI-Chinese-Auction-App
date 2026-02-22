using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API.Models;

public interface IAuthService
{
    string GenerateToken(Person user);
}

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IConfiguration config, ILogger<AuthService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public string GenerateToken(Person user)
    {
        try
        {
            var secretKey = _config["JwtSettings:SecretKey"];

            if (string.IsNullOrEmpty(secretKey))
            {
                _logger.LogError("JWT SecretKey is missing in configuration.");
                throw new InvalidOperationException("SecretKey is missing!");
            }

            if (string.IsNullOrEmpty(user.UserName))
            {
                _logger.LogWarning("Generating token for user with missing UserName. ID: {UserId}", user.Id);
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName ?? "Unknown"),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role ?? "Customer"),
                new Claim("CustomData", "AnyValue")
            };

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            _logger.LogInformation("Token generated for user: {UserId}", user.Id);

            return tokenString;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during token generation for user: {UserId}", user.Id);
            throw;
        }
    }
}