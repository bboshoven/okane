using System;
using MoneyBackend.Services.Repositories.Options.Common;

namespace MoneyBackend.Services.Repositories.Options
{
    public class RecurringPoolQueryOptions : BaseQueryOptions
    {
        public bool? IncludeDeleted { get; set; } = false;

        public Guid? RecurringPoolId { get; set; }

        public bool? IncludeEndedAt { get; set; }

        public DateTime? EndedAt { get; set; }
    }
}
