using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using ApiAlunos.Options.Jwt;
using Microsoft.Extensions.Options;
using ApiAlunos.Application.Services.Auth.Interfaces;

namespace ApiAlunos.Application.Services.Auth
{
    public class TokenService : ITokenService
    {
        private readonly JwtOptions _options;
 

        public TokenService(IOptions<JwtOptions> options ) {
            _options = options.Value;
            
        }



        public (string Token, DateTime Expires) GenerateAccessToken(IEnumerable<Claim> claims) {
            var expires = DateTime.UtcNow.AddMinutes(_options.TokenValidityInMinutes);

            var key = new SymmetricSecurityKey(
           Encoding.UTF8.GetBytes(_options.SecretKey)
            );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expires,
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                IssuedAt = DateTime.UtcNow,
                SigningCredentials = credentials
            };

            var handler = new JwtSecurityTokenHandler();
            var tokenString = handler.WriteToken(handler.CreateToken(tokenDescriptor));

            return (Token: tokenString, Expires: expires);
        }

        public ClaimsPrincipal GetFromExpiredToken(string token) {

            var key = new SymmetricSecurityKey(
           Encoding.UTF8.GetBytes(_options.SecretKey)
            );   

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false, 
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidIssuer = _options.Issuer,
                ValidAudience = _options.Audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var principal = tokenHandler.ValidateToken(
                token,
                tokenValidationParameters,
                out SecurityToken validatedToken
            );

            if (validatedToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.OrdinalIgnoreCase)) {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }



        public string GenerateRefreshToken() {
            var secureRandomBytes = new byte[128];

            using var randomNumberGenerator = RandomNumberGenerator.Create();

            randomNumberGenerator.GetBytes(secureRandomBytes);

            var refreshToken = Convert.ToBase64String(secureRandomBytes);
            
            return refreshToken;
        }
    }
}
