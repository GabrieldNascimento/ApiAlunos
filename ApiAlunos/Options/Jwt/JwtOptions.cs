namespace ApiAlunos.Options.Jwt
{
    public sealed class JwtOptions
    {
        public const string SectionName = "JWT";

        public required string SecretKey { get; init; }
        public required string Issuer { get; init; }
        public required string Audience { get; init; }
        public required double TokenValidityInMinutes { get; init; }
    }
}
