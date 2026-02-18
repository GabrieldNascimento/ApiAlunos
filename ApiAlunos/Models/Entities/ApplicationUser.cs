using Microsoft.AspNetCore.Identity;

namespace ApiAlunos.Models.Entities
{

    /// <summary>
    /// Represents the authenticated user of the application,
    /// extending ASP.NET Core Identity with refresh token support.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
    }   
}
