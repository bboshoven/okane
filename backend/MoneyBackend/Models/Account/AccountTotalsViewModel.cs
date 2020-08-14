using System.ComponentModel.DataAnnotations;
using MoneyBackend.Models.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Account
{
    [SwaggerSchema(Required = new[] { "id", "createdAt", "changedAt", "name", "number", "main", "total" })]
    public class AccountTotalsViewModel : BaseViewModel
    {
        [Required]
        public string Name { get; set; } = "Unknown name";

        [Required]
        public string Number { get; set; } = "Unknown number";

        [Required]
        public bool Main { get; set; }

        [Required]
        public decimal Total { get; set; }
    }
}
