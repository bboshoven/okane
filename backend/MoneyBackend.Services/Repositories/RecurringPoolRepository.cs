using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class RecurringPoolRepository : BaseRepository<RecurringPool>
    {
        public RecurringPoolRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base(moneyDbContext, userContext)
        {
        }

        public IQueryable<RecurringPool> AllRecurringPools(RecurringPoolQueryOptions recurringPoolQueryOptions)
        {
            return All(recurringPoolQueryOptions)
                .WhereDeleted(recurringPoolQueryOptions.IncludeDeleted)
                .WhereEnvironment(CurrentUser.EnvironmentId)
                .WhereIncludeEndedAt(recurringPoolQueryOptions.IncludeEndedAt)
                .UntilEndedAt(recurringPoolQueryOptions.EndedAt)
                .WhereRecurringPool(recurringPoolQueryOptions.RecurringPoolId);
        }
    }
}
