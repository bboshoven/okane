using System;
using System.Linq;
using MoneyBackend.Persistence.Entities;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class RecurringPoolExtensions
    {
        internal static IQueryable<RecurringPool> WhereDeleted(this IQueryable<RecurringPool> recurringPools, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return recurringPools;
            }
            if (includeDeleted.Value)
            {
                return recurringPools.Where(i => i.DeletedAt.HasValue);
            }
            return recurringPools.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<RecurringPool> WhereEnvironment(this IQueryable<RecurringPool> recurringPools, Guid? environmentId)
        {
            if (!environmentId.HasValue)
            {
                return recurringPools;
            }
            return recurringPools.Where(i => i.EnvironmentId == environmentId.Value);
        }

        internal static IQueryable<RecurringPool> WhereRecurringPool(this IQueryable<RecurringPool> recurringPools, Guid? recurringPoolId)
        {
            if (!recurringPoolId.HasValue)
            {
                return recurringPools;
            }
            return recurringPools.Where(i => i.Id == recurringPoolId.Value);
        }

        internal static IQueryable<RecurringPool> WhereIncludeEndedAt(this IQueryable<RecurringPool> recurringPools, bool? includeEndedAt)
        {
            if (!includeEndedAt.HasValue)
            {
                return recurringPools;
            }
            if (includeEndedAt.Value)
            {
                return recurringPools.Where(i => i.EndedAt.HasValue);
            }
            return recurringPools.Where(i => !i.EndedAt.HasValue);
        }

        internal static IQueryable<RecurringPool> UntilEndedAt(this IQueryable<RecurringPool> recurringPools, DateTime? endedAt)
        {
            if (!endedAt.HasValue)
            {
                return recurringPools;
            }
            return recurringPools.Where(i => !i.EndedAt.HasValue || i.EndedAt > endedAt);
        }
    }
}
