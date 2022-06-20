using System;
using MoneyBackend.Services.Repositories.Options.Common;
using NodaTime;

namespace MoneyBackend.Services.Repositories.Options
{
    public class PoolQueryOptions : BaseQueryOptions
    {
        public bool? IncludeDeleted { get; set; } = false;

        public Guid? PoolId { get; set; }

        public LocalDate? After { get; set; }

        public bool? IncludeClosed { get; set; }
    }
}
