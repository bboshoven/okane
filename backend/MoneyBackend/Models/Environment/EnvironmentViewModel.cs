using System.ComponentModel.DataAnnotations;
using MoneyBackend.Models.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Environment
{
    [SwaggerSchema(Required = new[] { "purpose", "id", "createdAt", "changedAt" })]
    public class EnvironmentViewModel : BaseViewModel
    {
        [Required]
        public string Purpose { get; set; } = "Unknown";

        public string? Company { get; set; }
    }
}
