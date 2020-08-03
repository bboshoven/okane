using System;

namespace MoneyBackend.Persistence.Entities
{
    public class PoolLabel
    {
        private Pool? _pool;

        private Label? _label;

        public Guid PoolId { get; set; }

        public Pool Pool
        {
            get => _pool ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Pool));
            set => _pool = value;
        }

        public Guid LabelId { get; set; }

        public Label Label
        {
            get => _label ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Label));
            set => _label = value;
        }
    }
}