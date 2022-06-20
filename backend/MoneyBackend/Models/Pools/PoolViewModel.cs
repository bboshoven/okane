using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Models.Common;
using NodaTime;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "name", "amount", "startsAt", "id", "createdAt", "changedAt", "type", "labels" })]
    public class PoolViewModel : BaseViewModel
    {
        [Required]
        public string Name { get; set; } = "Unknown pool";

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public LocalDate StartsAt { get; set; } 

        [Required]
        public PoolType Type { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();

        public Period? Period { get; set; }

        public LocalDate? ClosedAt { get; set; }

        public ScaleType? ScaleType { get; set; }

        public decimal? TransactionAmount { get; set; }
    }
}
