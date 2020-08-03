using System;
using System.Collections.Generic;
using MoneyBackend.Persistence.Entities.Common;

namespace MoneyBackend.Persistence.Entities
{
    public class Environment : EntityBase
    {
        private User? _user;

        public Environment()
        {
            Purpose = $"Purpose {Id}";
        }

        public string? Company { get; set; }

        public string Purpose { get; set; }

        public Guid UserId { get; set; }

        public User User
        {
            get => _user ?? throw new InvalidOperationException("Uninitialized property: " + nameof(User));
            set => _user = value;
        }

        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();

        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();

        public ICollection<RecurringPool> RecurringPools { get; set; } = new HashSet<RecurringPool>();

        public ICollection<RecurringTransaction> RecurringTransactions { get; set; } = new HashSet<RecurringTransaction>();

        public ICollection<Attachment> Attachments { get; set; } = new HashSet<Attachment>();

        public ICollection<Label> Labels { get; set; } = new HashSet<Label>();
    }
}
