using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Services.Models.Pools
{
    public class PoolModel : BaseModel
    {
        public string Name { get; set; } = "Unknown pool";

        public decimal Amount { get; set; }

        public DateTimeOffset Until { get; set; }

        public Guid? RecurringPoolId { get; set; }

        public Guid EnvironmentId { get; set; }

        public PoolType Type { get; set; }

        public int? SplitFactorQuantity { get; set; }

        public int? SplitQuantity { get; set; }

        public RecurrenceType? SplitType { get; set; }

        public ScaleType? ScaleType { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();

        public DateTimeOffset? ClosedAt { get; set; }

        public decimal? TransactionAmount { get; set; }
    }
}
