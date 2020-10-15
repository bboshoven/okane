using System;
using MoneyBackend.Services.Repositories.Options.Common;

namespace MoneyBackend.Services.Repositories.Options
{
    public class PoolQueryOptions : BaseQueryOptions
    {
        public bool? IncludeDeleted { get; set; } = false;

        public Guid? PoolId { get; set; }

        public bool? IncludeRecurringPool { get; set; } = false;

        public DateTime? After { get; set; }

        public bool? IncludeClosed { get; set; }
    }
}
