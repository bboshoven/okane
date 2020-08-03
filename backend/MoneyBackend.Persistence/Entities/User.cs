using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MoneyBackend.Persistence.Entities
{
    public class User : IdentityUser<Guid>
    {
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset ChangedAt { get; set; }

        public DateTimeOffset? DeletedAt { get; set; }

        public ICollection<Environment> Environments { get; set; } = new HashSet<Environment>();
    }
}
