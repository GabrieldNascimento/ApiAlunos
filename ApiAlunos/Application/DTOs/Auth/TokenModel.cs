namespace ApiAlunos.Application.DTOs.Auth
{
    /// <summary>
    /// Represents the authentication tokens returned after a successful login or token refresh.
    /// </summary>
    public class TokenModel
    {
        /// <summary>
        /// JWT access token used to authenticate API requests.
        /// </summary>
        /// <remarks>
        /// This token has a short expiration time and must be included
        /// in the Authorization header as a Bearer token.
        /// </remarks>
        /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
        public string? AccessToken { get; set; }

        /// <summary>
        /// Refresh token used to obtain a new access token after expiration.
        /// </summary>
        /// <remarks>
        /// This token typically has a longer expiration time
        /// and should be stored securely.
        /// </remarks>
        /// <example>d8f3a8c7f1b24a9e8b7c6d5e4f3a2b1c</example>
        public string? RefreshToken { get; set; }
    }

}
