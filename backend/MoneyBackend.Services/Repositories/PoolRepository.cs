using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class PoolRepository : BaseRepository<Pool>
    {
        public PoolRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base(moneyDbContext, userContext)
        {
        }

        public IQueryable<Pool> AllPools(PoolQueryOptions poolQueryOptions)
        {
            return All(poolQueryOptions)
                .WhereDeleted(poolQueryOptions.IncludeDeleted)
                .WhereEnvironment(CurrentUser.EnvironmentId)
                .WhereIncludeRecurringPool(poolQueryOptions.IncludeRecurringPool)
                .WherePool(poolQueryOptions.PoolId)
                .WhereUntilAfter(poolQueryOptions.After);
        }
    }
}
