using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using NodaTime;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "name", "amount", "startsAt", "scaleType", "id", "type", "labels", "closed" })]
    public class UpdatePoolInputModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = "Unknown pool";

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public LocalDate StartsAt { get; set; }

        public LocalDate? EndsAt { get; set; }

        [Required]
        public PoolType Type { get; set; }

        public Period? Period { get; set; }

        [Required]
        public ScaleType ScaleType { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        [Required]
        public bool Closed { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
