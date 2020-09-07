using System;
using System.Collections.Generic;
using System.Security.Principal;
using MoneyBackend.Constants;
using MoneyBackend.Persistence.Entities.Common;

namespace MoneyBackend.Persistence.Entities
{
    public class Pool : EntityBase
    {
        private Environment? _environment;

        public Pool()
        {
            Name = $"Pool {Id}";
        }

        public string Name { get; set; }

        public decimal Amount { get; set; }

        public DateTimeOffset Until { get; set; }

        public Guid? RecurringPoolId { get; set; }

        public RecurringPool? RecurringPool { get; set; }

        public Guid EnvironmentId { get; set; }

        public PoolType Type { get; set; }

        public int? SplitFactorQuantity { get; set; }

        public int? SplitQuantity { get; set; }

        public RecurrenceType? SplitType { get; set; }

        public ScaleType? ScaleType { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        public DateTimeOffset? ClosedAt { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();

        public ICollection<PoolLabel> Labels { get; set; } = new HashSet<PoolLabel>();
    }
}
