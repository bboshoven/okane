using System;
using MoneyBackend.Services.Repositories.Options.Common;

namespace MoneyBackend.Services.Repositories.Options
{
    public class TransactionQueryOptions : BaseQueryOptions
    {
        public bool? IncludeDeleted { get; set; } = false;

        public Guid? TransactionId { get; set; }

        public Guid? PoolId { get; set; }
    }
}
