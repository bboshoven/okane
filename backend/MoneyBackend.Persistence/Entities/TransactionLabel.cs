using System;

namespace MoneyBackend.Persistence.Entities
{
    public class TransactionLabel
    {
        private Transaction? _transaction;

        private Label? _label;

        public Guid TransactionId { get; set; }

        public Transaction Transaction
        {
            get => _transaction ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Transaction));
            set => _transaction = value;
        }

        public Guid LabelId { get; set; }

        public Label Label
        {
            get => _label ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Label));
            set => _label = value;
        }
    }
}