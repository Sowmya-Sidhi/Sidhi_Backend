using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
// Service for generating JWT tokens for user authentication.
namespace SidhiApi.Services
{
    public class JwtService
    {
        // Configuration to access JWT settings from appsettings.json
        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        // Generates a JWT token for the specified user details.
        public string GenerateToken(string userId, string username, string role)
        {
            var keyString = _config["Jwt:Key"] ?? throw new InvalidOperationException("Missing JWT configuration: Jwt:Key");
            //converting text key into encryted byte form 
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            //Use HMAC SHA-256 TO SIGN TOKENS 
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Define the claims to be included in the token
            //this information is encoded in the token and can be used to identify the user and their role
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.UniqueName, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            // Create the JWT token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_config["Jwt:ExpireMinutes"] ?? "60")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
