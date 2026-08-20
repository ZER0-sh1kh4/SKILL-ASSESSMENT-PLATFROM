using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Identity.Application.Interfaces;
using Identity.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Auth;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        // Step 1: Read JWT settings from appsettings.json
        var jwtSettings = _configuration.GetSection("JwtSettings");

        var secretKey = jwtSettings["SecretKey"];
        if (secretKey == null)
        {
            throw new InvalidOperationException("JwtSettings:SecretKey must be configured.");
        }

        var issuer = jwtSettings["Issuer"] ?? "Identity.API";
        var audience = jwtSettings["Audience"] ?? "TheInterviewClient";

        // Read token expiry from config, default to 120 minutes if not set
        double expiryInMinutes = 120;
        bool expiryParsed = double.TryParse(jwtSettings["ExpiryInMinutes"], out double parsedMins);
        if (expiryParsed)
        {
            expiryInMinutes = parsedMins;
        }

        // Step 2: Create a signing key from the secret string
        // The token is signed so it cannot be tampered with — anyone with the secret can verify it
        byte[] secretBytes = Encoding.UTF8.GetBytes(secretKey);
        var signingKey = new SymmetricSecurityKey(secretBytes);
        var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        // Step 3: Build the list of claims (pieces of info stored inside the token)
        // Claims are key-value pairs that describe who the user is
        var claims = new List<Claim>();
        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())); // user ID (for ASP.NET auth)
        claims.Add(new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString())); // "sub" = subject (standard JWT field for user ID)
        claims.Add(new Claim(JwtRegisteredClaimNames.UniqueName, user.Username));  // username
        claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));          // email
        claims.Add(new Claim(ClaimTypes.Role, user.Role.ToString()));              // role: Admin or Candidate
        claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())); // unique ID for this token

        // Step 4: Build the JWT token object with all the settings
        var token = new JwtSecurityToken(
            issuer: issuer,                                          // who issued this token
            audience: audience,                                      // who this token is intended for
            claims: claims,                                          // the user info stored in the token
            expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),   // when the token expires
            signingCredentials: signingCredentials                   // the key used to sign it
        );

        // Step 5: Convert the token object into a string (e.g. "eyJhbGci...")
        string tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return tokenString;
    }
}
