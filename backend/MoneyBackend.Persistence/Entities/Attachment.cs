using System;
using System.Collections.Generic;
using MoneyBackend.Persistence.Entities.Common;

namespace MoneyBackend.Persistence.Entities
{
    public class Attachment : EntityBase
    {
        private Environment? _environment;

        public Attachment()
        {
            Location = "";
        }

        public string? FileName { get; set; }

        public string Location { get; set; }

        public Guid EnvironmentId { get; set; }

        public Environment Environment
        {
            get => _environment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Environment));
            set => _environment = value;
        }

        public ICollection<TransactionAttachment> Transactions { get; set; } = new HashSet<TransactionAttachment>();
    }
}
