using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Account
{
    [SwaggerSchema(Required = new[] { "name", "number", "main" })]
    public class AddAccountInputModel
    {
        [Required]
        public string Name { get; set; } = "Unknown name";

        [Required]
        public string Number { get; set; } = "Unknown number";

        [Required]
        public bool Main { get; set; }

        public string? Category { get; set; }
    }
}
