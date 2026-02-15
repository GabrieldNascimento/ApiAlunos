namespace ApiAlunos.Options.Jwt
{
    /// <summary>
    /// Represents JWT configuration settings used for
    /// token generation and validation.
    /// </summary>
    public sealed class JwtOptions
    {
        /// <summary>
        /// Configuration section name in appsettings.json.
        /// </summary>
        public const string SectionName = "JWT";

        /// <summary>
        /// Symmetric secret key used to sign JWT tokens.
        /// Must be at least 32 characters long.
        /// </summary>
        public required string SecretKey { get; init; }

        /// <summary>
        /// The token issuer (iss claim).
        /// </summary>
        public required string Issuer { get; init; }

        /// <summary>
        /// The intended audience for the token (aud claim).
        /// </summary>
        public required string Audience { get; init; }

        /// <summary>
        /// Token validity duration in minutes.
        /// </summary>
        public required double TokenValidityInMinutes { get; init; }
    }

}
