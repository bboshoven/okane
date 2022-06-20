using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Services.Models.Common;
using NodaTime;

namespace MoneyBackend.Services.Models.Pools
{
    public class PoolModel : BaseModel
    {
        public string Name { get; set; } = "Unknown pool";

        public decimal Amount { get; set; }

        public LocalDate StartsAt { get; set; }

        public Guid EnvironmentId { get; set; }

        public PoolType Type { get; set; }

        public ScaleType? ScaleType { get; set; }

        public Period? Period { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();

        public LocalDate? ClosedAt { get; set; }

        public decimal? TransactionAmount { get; set; }
    }
}
