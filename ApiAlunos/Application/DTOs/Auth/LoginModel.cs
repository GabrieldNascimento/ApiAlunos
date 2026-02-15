using System.ComponentModel.DataAnnotations;

namespace ApiAlunos.Application.DTOs.Auth
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Represents the credentials required for user authentication.
    /// </summary>
    public class LoginModel
    {
        /// <summary>
        /// User login identifier.
        /// </summary>
        /// <remarks>
        /// This value is required and may represent a username or email,
        /// depending on the authentication configuration.
        /// </remarks>
        /// <example>john.doe</example>
        [Required(ErrorMessage = "Login name is required")]
        public string LoginName { get; set; }

        /// </summary>
        /// <remarks>
        /// This field is required and must match the stored credentials.
        /// </remarks>
        /// <example>P@ssw0rd123</example>
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }

}
