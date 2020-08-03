using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class RecurringTransactionRepository : BaseRepository<RecurringTransaction>
    {
        public RecurringTransactionRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base (moneyDbContext, userContext)
        {
        }

        public IQueryable<RecurringTransaction> AllRecurringTransactions(RecurringTransactionQueryOptions recurringTransactionQueryOptions)
        {
            return All(recurringTransactionQueryOptions)
                .WhereDeleted(recurringTransactionQueryOptions.IncludeDeleted)
                .WhereEnvironment(CurrentUser.EnvironmentId);
        }
    }
}
