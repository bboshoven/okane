using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Models.Labels;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "name", "amount", "until", "scaleType", "id", "type", "labels", "closed" })]
    public class UpdatePoolInputModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = "Unknown pool";

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTimeOffset Until { get; set; }

        public int? SplitFactorQuantity { get; set; }

        public Guid? RecurringPoolId { get; set; }

        [Required]
        public PoolType Type { get; set; }

        public int? SplitQuantity { get; set; }

        public RecurrenceType? SplitType { get; set; }

        [Required]
        public ScaleType ScaleType { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        [Required]
        public bool Closed { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
