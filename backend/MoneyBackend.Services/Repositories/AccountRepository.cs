using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class AccountRepository : BaseRepository<Account>
    {
        public AccountRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base(moneyDbContext, userContext)
        {
        }

        public IQueryable<Account> AllAccounts(AccountQueryOptions accountQueryOptions)
        {
            return All(accountQueryOptions)
                .WhereDeleted(accountQueryOptions.IncludeDeleted)
                .WhereAccountId(accountQueryOptions.AccountId)
                .WhereEnvironment(CurrentUser.EnvironmentId);
        }
    }
}
