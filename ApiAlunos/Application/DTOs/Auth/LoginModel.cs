using System.ComponentModel.DataAnnotations;

namespace ApiAlunos.Application.DTOs.Auth
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Login name is required")]
        public string LoginName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
