using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Services.Models.Pools
{
    public class RecurringPoolModel : BaseModel
    {
        public string Name { get; set; } = "Unknown recurring pool";

        public decimal Amount { get; set; }

        public DateTime At { get; set; }

        public DateTime? EndedAt { get; set; }

        public int RecurrenceQuantity { get; set; }

        public RecurrenceType RecurrenceType { get; set; }

        public Guid EnvironmentId { get; set; }

        public PoolType Type { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
