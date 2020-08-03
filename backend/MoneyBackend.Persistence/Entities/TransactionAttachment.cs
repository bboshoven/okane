using System;

namespace MoneyBackend.Persistence.Entities
{
    public class TransactionAttachment
    {
        private Transaction? _transaction;

        private Attachment? _attachment;

        public Guid TransactionId { get; set; }

        public Transaction Transaction
        {
            get => _transaction ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Transaction));
            set => _transaction = value;
        }

        public Guid AttachmentId { get; set; }

        public Attachment Attachment
        {
            get => _attachment ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Attachment));
            set => _attachment = value;
        }
    }
}