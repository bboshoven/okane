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
using MoneyBackend.Constants;
using System.Collections.Generic;
using MoneyBackend.Services.Models.Common;
using NodaTime;

namespace MoneyBackend.Services.Transactions
{
    public class TransactionService : BaseService
    {
        private readonly TransactionRepository _transactionRepository;
        private readonly LabelService _labelService;
        private readonly PoolRepository _poolRepository;
        private readonly AccountRepository _accountRepository;

        public TransactionService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            TransactionRepository transactionRepository,
            PoolRepository poolRepository,
            LabelService labelService,
            AccountRepository accountRepository)
            : base(moneyDbContext, userContext)
        {
            _transactionRepository = transactionRepository;
            _labelService = labelService;
            _poolRepository = poolRepository;
            _accountRepository = accountRepository;
        }

        public async Task<TransactionOverviewModel> OverviewAsync()
        {
            return new TransactionOverviewModel
            {
                Accounts = await _accountRepository.AllAccounts(new AccountQueryOptions())
                .Select(i => new DropdownModel
                {
                    Id = i.Id,
                    Label = i.Name,
                    Entity = DropdownEntityType.Account
                })
                .ToArrayAsync(),
                Pools = (await _poolRepository.AllPools(new PoolQueryOptions
                {
                    After = LocalDate.FromDateTime(DateTime.Now).PlusMonths(1)
                }).OrderBy(p => p.StartsAt).Select(p => new
                {
                    p.Id,
                    Label = p.Name,
                    p.StartsAt,
                    Entity = DropdownEntityType.Pool
                }).ToArrayAsync()).Select(i =>
                {
                    return new DropdownModel
                    {
                        Id = i.Id,
                        Label = $"{i.Label} {i.StartsAt:dd-MM-yyyy}",
                        Entity = i.Entity
                    };
                }),
                Labels = (await _labelService.AllLabelsAsync(new LabelQueryOptions())).Select(i => i.Name).ToArray()
            };
        }

        public async Task<TransactionModel[]> AllTransactionsAsync(TransactionQueryOptions transactionQueryOptions)
        {
            return await _transactionRepository
                .AllTransactions(transactionQueryOptions)
                .Include(i => i.Account)
                .Include(i => i.DestinationAccount)
                .Include(i => i.Labels)
                    .ThenInclude(i => i.Label)
                .Select(i => new TransactionModel
                {
                    AccountId = i.AccountId,
                    AccountNumber = i.Account != null ? i.Account.Number : null,
                    AccountName = i.Account != null ? i.Account.Name : null,
                    AccountCategory = i.Account != null ? i.Account.Category : null,
                    Amount = i.Amount,
                    At = i.At,
                    ChangedAt = i.ChangedAt,
                    CreatedAt = i.CreatedAt,
                    DeletedAt = i.DeletedAt,
                    Description = i.Description,
                    DestinationAccountId = i.DestinationAccountId,
                    DestinationAccountName = i.DestinationAccount != null ? i.DestinationAccount.Name : null,
                    DestinationAccountNumber = i.DestinationAccount != null ? i.DestinationAccount.Number : i.DestinationAccountNumber,
                    DestinationAccountCategory = i.DestinationAccount != null ? i.DestinationAccount.Category : null,
                    Id = i.Id,
                    PoolId = i.PoolId,
                    Labels = i.Labels.Select(l => l.Label.Name)
                })
                .ToArrayAsync();
        }

        public async Task<TransactionModel?> AddTransactionAsync(AddTransactionModel addTransaction)
        {
            if (!addTransaction.AccountId.HasValue)
            {
                var account = await _accountRepository.Set.FirstOrDefaultAsync(i => i.EnvironmentId == EnvironmentId && i.Main);
                if (account == null)
                {
                    return null;
                }
                addTransaction.AccountId = account.Id;
            }
            var transaction = new Transaction
            {
                AccountId = addTransaction.AccountId.Value,
                Amount = addTransaction.Amount,
                At = addTransaction.At ?? LocalDate.FromDateTime(DateTime.Now),
                Description = addTransaction.Description,
                EnvironmentId = EnvironmentId,
                PoolId = addTransaction.PoolId,
                DestinationAccountId = addTransaction.DestinationAccountId,
                DestinationAccountNumber = !addTransaction.DestinationAccountId.HasValue
                    ? addTransaction.DestinationAccountNumber
                    : null
            };
            _transactionRepository.Add(transaction);
            var labels = new List<string>(addTransaction.Labels);
            if (addTransaction.PoolId.HasValue)
            {
                var pool = await _poolRepository.AllPools(new PoolQueryOptions
                {
                    IncludeClosed = null,
                    IncludeDeleted = null,
                    PoolId = addTransaction.PoolId.Value,
                    AsNoTracking = false
                })
                .Include(i => i.Labels)
                .ThenInclude(i => i.Label)
                .FirstOrDefaultAsync();
                if (pool != null)
                {
                    labels.AddRange(pool.Labels.Select(l => l.Label.Name));
                    if (addTransaction.ClosePool.HasValue && addTransaction.ClosePool.Value && !pool.ClosedAt.HasValue)
                    {
                        pool.ClosedAt = LocalDate.FromDateTime(DateTime.Now);
                    }
                }
            }
            await UpdateTransactionLabelsAsync(transaction, labels.Distinct().ToArray());
            if (addTransaction.DestinationAccountId.HasValue)
            {
                var incomingTransaction = new Transaction
                {
                    AccountId = addTransaction.DestinationAccountId.Value,
                    Amount = addTransaction.Amount * -1,
                    At = addTransaction.At ?? LocalDate.FromDateTime(DateTime.Now),
                    Description = addTransaction.Description,
                    EnvironmentId = EnvironmentId,
                    PoolId = addTransaction.PoolId,
                    DestinationAccountId = addTransaction.AccountId
                };
                _transactionRepository.Add(incomingTransaction);
                await UpdateTransactionLabelsAsync(incomingTransaction, labels.Distinct().ToArray());
            }
            await CommitAsync();
            return (await AllTransactionsAsync(new TransactionQueryOptions
            {
                TransactionId = transaction.Id
            })).FirstOrDefault();
        }

        public async Task<TransactionModel?> UpdateTransactionAsync(UpdateTransactionModel updateTransaction)
        {
            var transaction = await _transactionRepository.AllTransactions(new TransactionQueryOptions
            {
                TransactionId = updateTransaction.Id,
                AsNoTracking = false
            }).Include(i => i.Labels).FirstOrDefaultAsync();
            if (transaction == null)
            {
                throw new CustomException($"No transaction with TransactionId {updateTransaction.Id} found.");
            }

            transaction.Amount = updateTransaction.Amount;
            transaction.At = updateTransaction.At ?? LocalDate.FromDateTime(DateTime.Now);
            transaction.Description = updateTransaction.Description;
            transaction.PoolId = updateTransaction.PoolId;
            transaction.DestinationAccountId = updateTransaction.DestinationAccountId;
            transaction.DestinationAccountNumber = !updateTransaction.DestinationAccountId.HasValue
                ? updateTransaction.DestinationAccountNumber
                : null;
            var labels = new List<string>(updateTransaction.Labels);
            if (updateTransaction.PoolId.HasValue)
            {
                var pool = await _poolRepository.AllPools(new PoolQueryOptions
                {
                    IncludeClosed = null,
                    IncludeDeleted = null,
                    PoolId = updateTransaction.PoolId.Value,
                    AsNoTracking = false
                })
                .Include(i => i.Labels)
                .ThenInclude(i => i.Label)
                .FirstOrDefaultAsync();
                if (pool != null)
                {
                    labels.AddRange(pool.Labels.Select(l => l.Label.Name));
                    if (updateTransaction.ClosePool.HasValue && updateTransaction.ClosePool.Value && !pool.ClosedAt.HasValue)
                    {
                        pool.ClosedAt = LocalDate.FromDateTime(DateTime.Now);
                    }
                }
            }
            await UpdateTransactionLabelsAsync(transaction, labels.Distinct().ToArray());
            await CommitAsync();
            return (await AllTransactionsAsync(new TransactionQueryOptions
            {
                TransactionId = updateTransaction.Id
            })).FirstOrDefault();
        }

        public async Task UpdateTransactionLabelsAsync(Transaction transaction, string[] labelModels)
        {
            var labels = await _labelService.AddLabels(labelModels);
            foreach (var label in transaction.Labels.Where(l => !labels.Contains(l.LabelId)).ToArray())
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

        public async Task DeleteTransactionAsync(Guid transactionId)
        {
            var transaction = await _transactionRepository.AllTransactions(new TransactionQueryOptions
            {
                AsNoTracking = false,
                TransactionId = transactionId
            }).FirstOrDefaultAsync();
            if (transaction != null)
            {
                transaction.DeletedAt = DateTime.UtcNow;
                _transactionRepository.Update(transaction);
                await CommitAsync();
            }
        }
    }
}
