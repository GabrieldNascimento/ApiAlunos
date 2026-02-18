    using System.Text;
    using ApiAlunos.Options.Jwt;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.Extensions.Options;
    using Microsoft.IdentityModel.Tokens;
namespace ApiAlunos.Authentication
{

    /// <summary>
    /// Configures JWT bearer authentication options
    /// using values defined in <see cref="JwtOptions"/>.
    /// </summary>
    /// <remarks>
    /// Sets token validation parameters such as issuer,
    /// audience, lifetime validation and signing key.
    /// </remarks>
    public sealed class JwtBearerOptionsSetup
        : IConfigureOptions<JwtBearerOptions>
    {
        private readonly JwtOptions _jwt;

        public JwtBearerOptionsSetup(IOptions<JwtOptions> jwt) {
            _jwt = jwt.Value;
        }


        /// <summary>
        /// Configures the JWT bearer authentication options.
        /// </summary>
        public void Configure(JwtBearerOptions options) {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwt.SecretKey)
            );

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = key,

                ClockSkew = TimeSpan.FromMinutes(2)
            };
        }
    }

}
