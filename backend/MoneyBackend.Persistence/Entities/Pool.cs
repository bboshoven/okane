using System;
using System.Collections.Generic;
using System.Security.Principal;
using MoneyBackend.Constants;
using MoneyBackend.Persistence.Entities.Common;
using NodaTime;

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

        public LocalDate StartsAt { get; set; }

        public Guid EnvironmentId { get; set; }

        public PoolType Type { get; set; }

        public Period? Period { get; set; }

        public ScaleType? ScaleType { get; set; }

        public decimal? ScaleStartAmount { get; set; }

        public LocalDate? ClosedAt { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();

        public ICollection<PoolLabel> Labels { get; set; } = new HashSet<PoolLabel>();
    }
}
