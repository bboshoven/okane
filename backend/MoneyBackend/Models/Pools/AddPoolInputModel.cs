using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using NodaTime;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "name", "amount", "startsAt", "scaleType", "type", "labels", "closed" })]
    public class AddPoolInputModel
    {
        [Required]
        public string Name { get; set; } = "Unknown pool";

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public LocalDate StartsAt { get; set; }

        [Required]
        public PoolType Type { get; set; }

        public LocalDate? EndsAt { get; set; }

        [Required]
        public ScaleType ScaleType { get; set; }

        public Period? Period { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        [Required]
        public bool Closed { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
