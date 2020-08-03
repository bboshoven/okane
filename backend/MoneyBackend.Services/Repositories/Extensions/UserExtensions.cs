using System;
using System.Linq;
using MoneyBackend.Persistence.Entities;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class UserExtensions
    {
        internal static IQueryable<User> WhereDeleted(this IQueryable<User> users, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return users;
            }
            if (includeDeleted.Value)
            {
                return users.Where(i => i.DeletedAt.HasValue);
            }
            return users.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<User> WhereUserName(this IQueryable<User> users, string? userName)
        {
            if (userName == null)
            {
                return users;
            }
            return users.Where(i => i.NormalizedUserName == userName.ToUpper());
        }
    }
}
