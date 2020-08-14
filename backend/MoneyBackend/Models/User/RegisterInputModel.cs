using System.ComponentModel.DataAnnotations;

namespace MoneyBackend.Models.User
{
    public class RegisterInputModel
    {
        [Required]
        public string? UserName { get; set; }

        [Required]
        public string? Password { get; set; }

        [Required]
        public string? RepeatPassword { get; set; }
    }
}
