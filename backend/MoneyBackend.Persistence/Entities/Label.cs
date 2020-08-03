using System;
using System.Collections.Generic;
using MoneyBackend.Persistence.Entities.Common;

namespace MoneyBackend.Persistence.Entities
{
    public class Label : EntityBase
    {
        private Environment? _environment;

        public Label()
        {
            Name = $"Label {Id}";
        }

        public string Name { get; set; }

        public Guid EnvironmentId { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<TransactionLabel> Transactions { get; set; } = new HashSet<TransactionLabel>();

        public ICollection<RecurringPoolLabel> RecurringPools { get; set; } = new HashSet<RecurringPoolLabel>();

        public ICollection<PoolLabel> Pools { get; set; } = new HashSet<PoolLabel>();
    }
}
