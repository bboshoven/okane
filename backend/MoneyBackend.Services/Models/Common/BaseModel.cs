using System;
using System.Collections.Generic;
using System.Text;

namespace MoneyBackend.Services.Models.Common
{
    public abstract class BaseModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset? DeletedAt { get; set; }
    }
}
