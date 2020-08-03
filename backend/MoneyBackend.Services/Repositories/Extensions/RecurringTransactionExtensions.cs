using System;
using System.Linq;
using MoneyBackend.Persistence.Entities;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class RecurringTransactionExtensions
    {
        internal static IQueryable<RecurringTransaction> WhereDeleted(this IQueryable<RecurringTransaction> transactions, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return transactions;
            }
            if (includeDeleted.Value)
            {
                return transactions.Where(i => i.DeletedAt.HasValue);
            }
            return transactions.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<RecurringTransaction> WhereEnvironment(this IQueryable<RecurringTransaction> transactions, Guid? environmentId)
        {
            if (!environmentId.HasValue)
            {
                return transactions;
            }
            return transactions.Where(i => i.EnvironmentId == environmentId.Value);
        }
    }
}
