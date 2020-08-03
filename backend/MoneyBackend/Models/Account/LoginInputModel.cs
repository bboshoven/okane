using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Account
{
    [SwaggerSchema(Required = new[] { "userName", "password" })]
    public class LoginInputModel
    {
        [Required]
        public string UserName { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }
}
