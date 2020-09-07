using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Models.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "name", "amount", "until", "id", "createdAt", "changedAt", "type", "labels" })]
    public class PoolViewModel : BaseViewModel
    {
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

        public ScaleType? ScaleType { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();

        public DateTimeOffset? ClosedAt { get; set; }

        public decimal? TransactionAmount { get; set; }
    }
}
