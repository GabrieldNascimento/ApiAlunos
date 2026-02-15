using System.ComponentModel.DataAnnotations;

namespace ApiAlunos.Application.DTOs.Auth
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Represents the data required to register a new user account.
    /// </summary>
    public class RegisterModel
    {
        /// <summary>
        /// Desired username for the new account.
        /// </summary>
        /// <example>john.doe</example>
        [Required(ErrorMessage = "User name is required")]
        public string UserName { get; set; }

        /// <summary>
        /// User email address.
        /// </summary>
        /// <remarks>
        /// Must be a valid email format.
        /// </remarks>
        /// <example>john.doe@email.com</example>
        [Required(ErrorMessage = "Email name is required")]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// Password for the new account.
        /// </summary>
        /// <remarks>
        /// Must comply with the application's password policy.
        /// </remarks>
        /// <example>P@ssw0rd123</example>
        [Required(ErrorMessage = "Password name is required")]
        public string Password { get; set; }
    }

}
