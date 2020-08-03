using System;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Labels
{
    [SwaggerSchema(Required = new[] { "id", "name" })]
    public class LabelViewModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = "Unknown label";
    }
}
