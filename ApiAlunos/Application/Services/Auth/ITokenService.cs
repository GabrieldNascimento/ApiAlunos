using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiAlunos.Application.Services.Auth
{
    public interface ITokenService
    {
        (string Token, DateTime Expires) GenerateAccessToken(IEnumerable<Claim> claims);

        string GenerateRefreshToken();

        ClaimsPrincipal GetFromExpiredToken(string token);  
    }
}
