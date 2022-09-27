using System;
using System.Collections.Generic;
using MoneyBackend.Persistence.Entities.Common;

namespace MoneyBackend.Persistence.Entities
{
    public class Account : EntityBase
    {
        private Environment? _environment;

        public Account()
        {
            Name = $"Account {Id}";
            Number = "-";
        }

        public string Name { get; set; }

        public string Number { get; set; }

        public bool Main { get; set; }

        public string? Category { get; set; }

        public Guid EnvironmentId { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();

        public ICollection<Transaction> DestinationTransactions { get; set; } = new HashSet<Transaction>();
    }
}
