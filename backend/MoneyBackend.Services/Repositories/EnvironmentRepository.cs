using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class EnvironmentRepository : BaseRepository<Environment>
    {
        public EnvironmentRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base (moneyDbContext, userContext)
        {
        }

        public IQueryable<Environment> AllEnvironments(EnvironmentQueryOptions environmentQueryOptions)
        {
            return All(environmentQueryOptions)
                .WhereDeleted(environmentQueryOptions.IncludeDeleted)
                .WhereUser(environmentQueryOptions.UserId);
        }
    }
}
