using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Constants;
using MoneyBackend.Services.Models.Labels;
using NodaTime;

namespace MoneyBackend.Models.Pools
{
    public class UpdatePoolModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = "Unknown pool";

        public decimal Amount { get; set; }

        public LocalDate StartsAt { get; set; }

        public LocalDate? EndsAt { get; set; }

        public Guid EnvironmentId { get; set; }

        public PoolType Type { get; set; }

        public ScaleType ScaleType { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        public Period? Period { get; set; }

        public bool Closed { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
