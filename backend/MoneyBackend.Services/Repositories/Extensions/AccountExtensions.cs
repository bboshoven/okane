using System;
using System.Linq;
using MoneyBackend.Persistence.Entities;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class RecurringTransactionExtensions
    {
        internal static IQueryable<Account> WhereDeleted(this IQueryable<Account> accounts, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return accounts;
            }
            if (includeDeleted.Value)
            {
                return accounts.Where(i => i.DeletedAt.HasValue);
            }
            return accounts.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<Account> WhereAccountId(this IQueryable<Account> accounts, Guid? accountId)
        {
            if (!accountId.HasValue)
            {
                return accounts;
            }
            return accounts.Where(i => i.Id == accountId.Value);
        }

        internal static IQueryable<Account> WhereEnvironment(this IQueryable<Account> accounts, Guid? environmentId)
        {
            if (!environmentId.HasValue)
            {
                return accounts;
            }
            return accounts.Where(i => i.EnvironmentId == environmentId.Value);
        }
    }
}
