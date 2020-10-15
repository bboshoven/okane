using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MoneyBackend.Persistence.Entities
{
    public class User : IdentityUser<Guid>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public DateTime? DeletedAt { get; set; }

        public ICollection<Environment> Environments { get; set; } = new HashSet<Environment>();
    }
}
