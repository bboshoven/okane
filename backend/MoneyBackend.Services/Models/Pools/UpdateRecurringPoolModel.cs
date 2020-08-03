using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Services.Models.Labels;

namespace MoneyBackend.Models.Pools
{
    public class UpdateRecurringPoolModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = "Unknown recurring pool";

        public decimal Amount { get; set; }

        public DateTimeOffset At { get; set; }

        public DateTimeOffset? EndedAt { get; set; }

        public int RecurrenceQuantity { get; set; }

        public RecurrenceType RecurrenceType { get; set; }

        public PoolType Type { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
