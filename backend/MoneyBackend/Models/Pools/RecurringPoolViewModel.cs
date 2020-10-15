using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Models.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "name", "amount", "at", "recurrenceQuantity", "recurrenceType", "id", "createdAt", "changedAt", "type", "labels" })]
    public class RecurringPoolViewModel : BaseViewModel
    {
        [Required]
        public string Name { get; set; } = "Unknown recurring pool";

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime At { get; set; }

        public DateTime? EndedAt { get; set; }

        [Required]
        public int RecurrenceQuantity { get; set; }

        [Required]
        public RecurrenceType RecurrenceType { get; set; }

        [Required]
        public PoolType Type { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
