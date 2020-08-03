using System;

namespace MoneyBackend.Persistence.Entities
{
    public class RecurringPoolLabel
    {
        private RecurringPool? _recurringPool;

        private Label? _label;

        public Guid RecurringPoolId { get; set; }

        public RecurringPool RecurringPool
        {
            get => _recurringPool ?? throw new InvalidOperationException("Uninitialized property: " + nameof(RecurringPool));
            set => _recurringPool = value;
        }

        public Guid LabelId { get; set; }

        public Label Label
        {
            get => _label ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Label));
            set => _label = value;
        }
    }
}