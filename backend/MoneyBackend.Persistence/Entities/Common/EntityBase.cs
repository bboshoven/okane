using System;

namespace MoneyBackend.Persistence.Entities.Common
{
    public abstract class EntityBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset? DeletedAt { get; set; }
    }
}
