using System;
using System.Collections.Generic;
using MoneyBackend.Constants;
using MoneyBackend.Persistence.Entities.Common;

namespace MoneyBackend.Persistence.Entities
{
    public class RecurringPool : EntityBase
    {
        private Environment? _environment;

        public RecurringPool()
        {
            Name = $"Recurring pool {Id}";
        }

        public string Name { get; set; }

        public decimal Amount { get; set; }

        public DateTimeOffset At { get; set; }

        public DateTimeOffset? EndedAt { get; set; }

        public int RecurrenceQuantity { get; set; }

        public RecurrenceType RecurrenceType { get; set; }

        public Guid EnvironmentId { get; set; }

        public PoolType Type { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<Pool> Pools { get; set; } = new HashSet<Pool>();

        public ICollection<RecurringPoolLabel> Labels { get; set; } = new HashSet<RecurringPoolLabel>();
    }
}
