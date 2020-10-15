using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Models.Labels;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "name", "amount", "at", "recurrenceQuantity", "recurrenceType", "id", "type", "labels" })]
    public class UpdateRecurringPoolInputModel
    {
        [Required]
        public Guid Id { get; set; }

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
