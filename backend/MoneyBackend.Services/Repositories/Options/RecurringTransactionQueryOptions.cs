using System;
using MoneyBackend.Services.Repositories.Options.Common;

namespace MoneyBackend.Services.Repositories.Options
{
    public class RecurringTransactionQueryOptions : BaseQueryOptions
    {
        public bool? IncludeDeleted { get; set; } = false;
    }
}
