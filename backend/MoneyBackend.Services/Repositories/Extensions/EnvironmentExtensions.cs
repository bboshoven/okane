using System;
using System.Linq;
using Environment = MoneyBackend.Persistence.Entities.Environment;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class EnvironmentExtensions
    {
        internal static IQueryable<Environment> WhereDeleted(this IQueryable<Environment> environments, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return environments;
            }
            if (includeDeleted.Value)
            {
                return environments.Where(i => i.DeletedAt.HasValue);
            }
            return environments.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<Environment> WhereUser(this IQueryable<Environment> environments, Guid? userId)
        {
            if (!userId.HasValue)
            {
                return environments;
            }
            return environments.Where(i => i.UserId == userId.Value);
        }
    }
}
