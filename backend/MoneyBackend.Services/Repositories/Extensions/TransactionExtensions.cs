using System;
using System.Linq;
using MoneyBackend.Persistence.Entities;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class TransactionExtensions
    {
        internal static IQueryable<Transaction> WhereDeleted(this IQueryable<Transaction> transactions, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return transactions;
            }
            if (includeDeleted.Value)
            {
                return transactions.Where(i => i.DeletedAt.HasValue);
            }
            return transactions.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<Transaction> WherePoolId(this IQueryable<Transaction> transactions, Guid? poolId)
        {
            if (!poolId.HasValue)
            {
                return transactions;
            }
            return transactions.Where(i => i.PoolId == poolId.Value);
        }

        internal static IQueryable<Transaction> WhereTransactionId(this IQueryable<Transaction> transactions, Guid? transactionId)
        {
            if (!transactionId.HasValue)
            {
                return transactions;
            }
            return transactions.Where(i => i.Id == transactionId.Value);
        }

        internal static IQueryable<Transaction> WhereEnvironment(this IQueryable<Transaction> transactions, Guid? environmentId)
        {
            if (!environmentId.HasValue)
            {
                return transactions;
            }
            return transactions.Where(i => i.EnvironmentId == environmentId.Value);
        }
    }
}
