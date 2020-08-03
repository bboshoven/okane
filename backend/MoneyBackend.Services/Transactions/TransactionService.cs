using System;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Repositories.Options;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Persistence.Entities;
using TransactionModel = MoneyBackend.Services.Models.Transactions.TransactionModel;
using MoneyBackend.Services.Models.Transactions;
using MoneyBackend.Services.Exceptions;
using MoneyBackend.Services.Labels;

namespace MoneyBackend.Services.Services
{
    public class TransactionService : BaseService
    {
        private readonly TransactionRepository _transactionRepository;
        private readonly LabelService _labelService;

        public TransactionService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            TransactionRepository transactionRepository,
            LabelService labelService)
            : base(moneyDbContext, userContext)
        {
            _transactionRepository = transactionRepository;
            _labelService = labelService;
        }

        public async Task<TransactionModel[]> AllTransactionsAsync(TransactionQueryOptions transactionQueryOptions)
        {
            return await _transactionRepository
                .AllTransactions(transactionQueryOptions)
                .Include(i => i.Account)
                .Select(i => new TransactionModel
                {
                    AccountId = i.AccountId,
                    AccountNumber = i.Account != null ? i.Account.Number : null,
                    AccountName = i.Account != null ? i.Account.Name : null,
                    Amount = i.Amount,
                    At = i.At,
                    ChangedAt = i.ChangedAt,
                    CreatedAt = i.CreatedAt,
                    DeletedAt = i.DeletedAt,
                    Description = i.Description,
                    Id = i.Id,
                    PoolId = i.PoolId,
                    Recurrence = i.Recurrence
                })
                .ToArrayAsync();
        }

        public async Task<Guid> AddTransactionAsync(AddTransactionModel addTransaction)
        {
            var transaction = new Transaction
            {
                AccountId = addTransaction.AccountId,
                Amount = addTransaction.Amount,
                At = addTransaction.At ?? DateTimeOffset.Now,
                Description = addTransaction.Description,
                EnvironmentId = EnvironmentId,
                PoolId = addTransaction.PoolId,
                RecurringTransactionId = addTransaction.RecurringTransactionId
            };
            _transactionRepository.Add(transaction);
            await UpdateTransactionLabelsAsync(transaction, addTransaction.Labels.ToArray());
            await CommitAsync();
            return transaction.Id;
        }

        public async Task UpdateTransactionAsync(UpdateTransactionModel updateTransaction)
        {
            var transaction = await _transactionRepository.AllTransactions(new TransactionQueryOptions
            {
                TransactionId = updateTransaction.TransactionId,
                AsNoTracking = false
            }).Include(i => i.Labels).FirstOrDefaultAsync();
            if (transaction == null)
            {
                throw new CustomException($"No transaction with TransactionId {updateTransaction.TransactionId} found.");
            }
            transaction.AccountId = updateTransaction.AccountId;
            transaction.Amount = updateTransaction.Amount;
            transaction.At = updateTransaction.At ?? DateTimeOffset.Now;
            transaction.Description = updateTransaction.Description;
            transaction.PoolId = updateTransaction.PoolId;
            transaction.RecurringTransactionId = updateTransaction.RecurringTransactionId;
            await UpdateTransactionLabelsAsync(transaction, updateTransaction.Labels.ToArray());
            await CommitAsync();
        }

        public async Task UpdateTransactionLabelsAsync(Transaction transaction, string[] labelModels)
        {
            var labels = await _labelService.AddLabels(labelModels);
            foreach (var label in transaction.Labels.Where(l => !labels.Contains(l.LabelId)))
            {
                transaction.Labels.Remove(label);
            }
            foreach (var label in labels)
            {
                if (!transaction.Labels.Any(i => i.LabelId == label))
                {
                    transaction.Labels.Add(new TransactionLabel
                    {
                        TransactionId = transaction.Id,
                        LabelId = label
                    });
                }
            }
        }
    }
}
