using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class TransactionRepository : BaseRepository<Transaction>
    {
        public TransactionRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base(moneyDbContext, userContext)
        {
        }

        public IQueryable<Transaction> AllTransactions(TransactionQueryOptions transactionQueryOptions)
        {
            return All(transactionQueryOptions)
                .WhereDeleted(transactionQueryOptions.IncludeDeleted)
                .WherePoolId(transactionQueryOptions.PoolId)
                .WhereTransactionId(transactionQueryOptions.TransactionId)
                .WhereEnvironment(CurrentUser.EnvironmentId);
        }
    }
}
