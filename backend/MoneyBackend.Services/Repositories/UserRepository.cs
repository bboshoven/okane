using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class UserRepository : BaseRepository<User>
    {
        public UserRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base (moneyDbContext, userContext)
        {
        }

        public IQueryable<User> AllUsers(UserQueryOptions userQueryOptions)
        {
            return All(userQueryOptions)
                .WhereDeleted(userQueryOptions.IncludeDeleted)
                .WhereUserName(userQueryOptions.UserName);
        }
    }
}
