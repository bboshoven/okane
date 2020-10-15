using System;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Common
{
    [SwaggerSchema(Required = new[] { "id", "createdAt", "changedAt" })]
    public abstract class BaseViewModel
    {
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public DateTime ChangedAt { get; set; } = DateTime.Now;

        public DateTime? DeletedAt { get; set; }
    }
}
