using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiAlunos.Application.Services.Auth.Interfaces
{
    using Microsoft.IdentityModel.Tokens;
    using System.Security.Claims;

    /// <summary>
    /// Provides functionality for generating and validating authentication tokens.
    /// </summary>
    /// <remarks>
    /// Responsible for issuing access tokens, refresh tokens,
    /// and extracting principals from expired tokens.
    /// </remarks>
    public interface ITokenService
    {
        /// <summary>
        /// Generates a signed JWT access token based on the provided claims.
        /// </summary>
        /// <param name="claims">Claims to be embedded in the token payload.</param>
        /// <returns>
        /// A tuple containing the generated token string and its expiration date (UTC).
        /// </returns>
        (string Token, DateTime Expires) GenerateAccessToken(IEnumerable<Claim> claims);

        /// <summary>
        /// Generates a cryptographically secure refresh token.
        /// </summary>
        /// <returns>A secure random refresh token string.</returns>
        string GenerateRefreshToken();

        /// <summary>
        /// Extracts a <see cref="ClaimsPrincipal"/> from an expired JWT token
        /// without validating its lifetime.
        /// </summary>
        /// <param name="token">Expired JWT token.</param>
        /// <returns>The claims principal extracted from the token.</returns>
        /// <exception cref="SecurityTokenException">
        /// Thrown when the token is invalid or malformed.
        /// </exception>
        ClaimsPrincipal GetFromExpiredToken(string token);
    }

}
