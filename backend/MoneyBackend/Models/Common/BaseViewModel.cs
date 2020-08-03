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
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

        [Required]
        public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset? DeletedAt { get; set; }
    }
}
