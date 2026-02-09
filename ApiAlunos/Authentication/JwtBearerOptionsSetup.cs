    using System.Text;
    using ApiAlunos.Options.Jwt;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.Extensions.Options;
    using Microsoft.IdentityModel.Tokens;
namespace ApiAlunos.Authentication
{

    public sealed class JwtBearerOptionsSetup
        : IConfigureOptions<JwtBearerOptions>
    {
        private readonly JwtOptions _jwt;

        public JwtBearerOptionsSetup(IOptions<JwtOptions> jwt) {
            _jwt = jwt.Value;
        }

        public void Configure(JwtBearerOptions options) {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwt.SecretKey)
            );

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = key,

                ClockSkew = TimeSpan.FromMinutes(2)
            };
        }
    }

}
