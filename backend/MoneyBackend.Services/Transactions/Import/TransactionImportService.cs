using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Models.Transactions;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Services.Transactions.Import
{
    public class TransactionImportService : BaseService
    {
        private readonly AccountRepository _accountRepository;
        private readonly TransactionRepository _transactionRepository;
        private readonly BankCsvReaderFactory _readerFactory;

        public TransactionImportService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            AccountRepository accountRepository,
            TransactionRepository transactionRepository,
            BankCsvReaderFactory readerFactory)
            : base(moneyDbContext, userContext)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _readerFactory = readerFactory;
        }

        public async Task<TransactionImportResultModel> ImportAsync(
            string bank,
            Stream file,
            CancellationToken cancellationToken)
        {
            var reader = _readerFactory.GetReader(bank);
            var environmentId = UserContext.EnvironmentId ?? throw new InvalidDataException("Select an environment first.");
            var accounts = await _accountRepository
                .AllAccounts(new AccountQueryOptions())
                .Where(a => a.Environment.UserId == UserContext.UserId && a.Environment.DeletedAt == null)
                .Select(a => new { a.Number, a.Id })
                .ToListAsync(cancellationToken);
            var byNumber = accounts.ToLookup(a => Normalize(a.Number));
            var pending = new Dictionary<Guid, Transaction>();
            var total = 0;
            foreach (var row in reader.Read(file))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (++total > 10000)
                {
                    throw new InvalidDataException("Upload at most 10,000 transactions per file.");
                }
                var number = Normalize(row.AccountNumber);
                var matches = byNumber[number];
                if (number is "" or "-" || matches.Count() != 1)
                {
                    throw new InvalidDataException($"Expected one matching active account at line {row.Line}.");
                }

                // Stable primary keys protect overlapping imports even when descriptions are edited later.
                var accountId = matches.Single().Id;
                var key = $"{reader.Bank}:{accountId}:{number}:{row.Reference}";
                var id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(key)).AsSpan(0, 16));
                if (pending.TryGetValue(id, out var previous) &&
                    (previous.At != row.Date || previous.Amount != row.Amount ||
                     previous.Description != row.Description || previous.DestinationAccountNumber != row.CounterpartyAccount))
                {
                    throw new InvalidDataException($"Conflicting transaction reference at line {row.Line}.");
                }

                pending[id] = new Transaction
                {
                    Id = id,
                    EnvironmentId = environmentId,
                    AccountId = accountId,
                    At = row.Date,
                    Amount = row.Amount,
                    Description = row.Description,
                    DestinationAccountNumber = row.CounterpartyAccount
                };
            }
            if (total == 0)
            {
                throw new InvalidDataException("The file contains no transactions.");
            }

            var ids = pending.Keys.ToArray();
            var existing = await _transactionRepository
                .AllTransactions(new TransactionQueryOptions { IncludeDeleted = null })
                .Where(t => ids.Contains(t.Id))
                .Select(t => t.Id)
                .ToListAsync(cancellationToken);
            foreach (var id in existing)
            {
                pending.Remove(id);
            }

            foreach (var transaction in pending.Values)
            {
                _transactionRepository.Add(transaction);
            }
            await CommitAsync(cancellationToken);
            return new TransactionImportResultModel
            {
                Imported = pending.Count,
                Skipped = total - pending.Count
            };
        }

        private static string Normalize(string number)
        {
            return number.Replace(" ", "").ToUpperInvariant();
        }
    }
}
