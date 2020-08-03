using System;
using System.Collections.Generic;
using MoneyBackend.Constants;
using MoneyBackend.Persistence.Entities.Common;

namespace MoneyBackend.Persistence.Entities
{
    public class RecurringTransaction : EntityBase
    {
        private Environment? _environment;

        public RecurringTransaction()
        {
            Description = $"Recurring transaction {Id}";
        }

        public string Description { get; set; }

        public decimal Amount { get; set; }

        public DateTimeOffset At { get; set; }

        public int? RecurrenceNumberOfTimes { get; set; }

        public DateTimeOffset? RecurrenceUntil { get; set; }

        public int RecurrenceQuantity { get; set; }

        public RecurrenceType RecurrenceType { get; set; }

        public Guid EnvironmentId { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
    }
}
