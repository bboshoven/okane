using System;
using System.Collections.Generic;
using MoneyBackend.Persistence.Entities.Common;
using NodaTime;

namespace MoneyBackend.Persistence.Entities
{
    public class Transaction : EntityBase
    {
        private Environment? _environment;
        private Account? _account;

        public Transaction()
        {
            Description = $"Transaction {Id}";
        }

        public string Description { get; set; }

        public decimal Amount { get; set; }

        public LocalDate At { get; set; }

        public Guid? PoolId { get; set; }

        public Pool? Pool { get; set; }

        public string? DestinationAccountNumber { get; set; }

        public Guid? DestinationAccountId { get; set; }

        public Account? DestinationAccount { get; set; }

        public Guid AccountId { get; set; }

        public Account Account
        {
            get => _account ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Account));
            set => _account = value;
        }

        public Guid EnvironmentId { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<TransactionAttachment> Attachments { get; set; } = new HashSet<TransactionAttachment>();

        public ICollection<TransactionLabel> Labels { get; set; } = new HashSet<TransactionLabel>();
    }
}
