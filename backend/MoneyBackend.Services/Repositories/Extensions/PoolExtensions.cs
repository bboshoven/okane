using System;
using System.Linq;
using MoneyBackend.Persistence.Entities;
using NodaTime;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class PoolExtensions
    {
        internal static IQueryable<Pool> WhereDeleted(this IQueryable<Pool> pools, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return pools;
            }
            if (includeDeleted.Value)
            {
                return pools.Where(i => i.DeletedAt.HasValue);
            }
            return pools.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<Pool> WhereClosed(this IQueryable<Pool> pools, bool? includeClosed)
        {
            if (!includeClosed.HasValue)
            {
                return pools;
            }
            if (includeClosed.Value)
            {
                return pools.Where(i => i.ClosedAt.HasValue);
            }
            return pools.Where(i => !i.ClosedAt.HasValue);
        }

        internal static IQueryable<Pool> WhereEnvironment(this IQueryable<Pool> pools, Guid? environmentId)
        {
            if (!environmentId.HasValue)
            {
                return pools;
            }
            return pools.Where(i => i.EnvironmentId == environmentId.Value);
        }

        internal static IQueryable<Pool> WherePool(this IQueryable<Pool> pools, Guid? poolId)
        {
            if (!poolId.HasValue)
            {
                return pools;
            }
            return pools.Where(i => i.Id == poolId.Value);
        }

        internal static IQueryable<Pool> WhereUntilAfter(this IQueryable<Pool> pools, LocalDate? after)
        {
            if (!after.HasValue)
            {
                return pools;
            }
            return pools.Where(i => i.StartsAt >= after.Value);
        }
    }
}
