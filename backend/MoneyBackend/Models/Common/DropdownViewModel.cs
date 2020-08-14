using System;
using System.ComponentModel.DataAnnotations;
using MoneyBackend.Constants;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Common
{
    [SwaggerSchema(Required = new[] { "id", "label", "entity" })]
    public class DropdownViewModel
    {
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Label { get; set; } = "";

        [Required]
        public DropdownEntityType Entity { get; set; }
    }
}
