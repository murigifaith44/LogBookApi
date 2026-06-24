using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LogBookApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace LogBookApi.Helpers
{
    public class TokenProviderHelper
    {
        public static object ApplicationClaims { get; private set; }

        public static (string, DateTime) GenerateAccessToken(AuthenticationSettings authenticationSettings, UserEntity user, string role)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(authenticationSettings.TokenSecret));
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claimsForToken = new List<Claim>
            {
             new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, role.ToUpper()),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                
            };

            var expirationDate = DateTime.UtcNow.AddMinutes(15);

            var jwtSecurityToken = new JwtSecurityToken(
                          authenticationSettings.Issuer,
                          authenticationSettings.Audience,
                          claimsForToken,
                          DateTime.UtcNow,
                          expirationDate,
                          signingCredentials);

            var tokenToReturn = new JwtSecurityTokenHandler()
               .WriteToken(jwtSecurityToken);

            return (tokenToReturn, expirationDate);
        }

        public static string GenerateRefreshToken(AuthenticationSettings authenticationSettings)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(authenticationSettings.RefreshTokenSecret));
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var expirationDate = DateTime.UtcNow.AddHours(12);

            var jwtSecurityToken = new JwtSecurityToken(
                          authenticationSettings.Issuer,
                          authenticationSettings.Audience,
                          null,
                          DateTime.UtcNow,
                          expirationDate,
                          signingCredentials);

            var tokenToReturn = new JwtSecurityTokenHandler()
              .WriteToken(jwtSecurityToken);

            return tokenToReturn;
        }

        public static bool ValidateRefreshToken(AuthenticationSettings authenticationSettings, string refreshToken)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(authenticationSettings.RefreshTokenSecret));

            var validationParameters = new TokenValidationParameters()
            {
                IssuerSigningKey = securityKey,
                ValidIssuer = authenticationSettings.Issuer,
                ValidAudience = authenticationSettings.Audience,
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ClockSkew = TimeSpan.Zero
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var result = tokenHandler.ValidateToken(refreshToken, validationParameters, out _);

            return result != null;
        }
    }

    public class AuthenticationSettings
    {
        public string Issuer { get; internal set; }
        public string Audience { get; internal set; }
        public char[] TokenSecret { get; internal set; }
        public char[] RefreshTokenSecret { get; internal set; }
    }
}
