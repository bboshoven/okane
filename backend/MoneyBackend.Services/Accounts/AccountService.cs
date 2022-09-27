using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Exceptions;
using MoneyBackend.Services.Models.Account;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Services.Accounts
{
    public class AccountService : BaseService
    {
        private readonly AccountRepository _accountRepository;

        public AccountService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            AccountRepository accountRepository)
            : base(moneyDbContext, userContext)
        {
            _accountRepository = accountRepository;
        }

        public async Task<AccountModel[]> AllAccountsAsync(AccountQueryOptions accountQueryOptions)
        {
            return await _accountRepository
                .AllAccounts(accountQueryOptions)
                .Select(i => new AccountModel
                {
                    ChangedAt = i.ChangedAt,
                    CreatedAt = i.CreatedAt,
                    DeletedAt = i.DeletedAt,
                    Id = i.Id,
                    Main = i.Main,
                    Name = i.Name,
                    Number = i.Number,
                    Category = i.Category
                })
                .ToArrayAsync();
        }

        public async Task<AccountModel?> AddAccountAsync(AddAccountModel addAccount)
        {
            var account = new Account
            {
                EnvironmentId = EnvironmentId,
                Main = addAccount.Main,
                Number = addAccount.Number,
                Name = addAccount.Name,
                Category = string.IsNullOrWhiteSpace(addAccount.Category) ? null : addAccount.Category
            };
            if (addAccount.Main)
            {
                var accounts = await _accountRepository.AllAccounts(new AccountQueryOptions
                {
                    AsNoTracking = false
                })
                .ToArrayAsync();
                foreach (var a in accounts.Where(a => a.Main))
                {
                    a.Main = false;
                }
            }
            _accountRepository.Add(account);
            await CommitAsync();
            return (await AllAccountsAsync(new AccountQueryOptions
            {
                AccountId = account.Id
            })).FirstOrDefault();
        }

        public async Task<AccountModel?> UpdateAccountAsync(UpdateAccountModel updateAccount)
        {
            var account = await _accountRepository.AllAccounts(new AccountQueryOptions
            {
                AccountId = updateAccount.Id,
                AsNoTracking = false
            }).FirstOrDefaultAsync();
            if (account == null)
            {
                throw new CustomException($"No account with AccountId {updateAccount.Id} found.");
            }
            if (updateAccount.Main)
            {
                var accounts = await _accountRepository.AllAccounts(new AccountQueryOptions
                {
                    AsNoTracking = false
                })
                .Where(i => i.Id != updateAccount.Id)
                .ToArrayAsync();
                foreach (var a in accounts.Where(a => a.Main))
                {
                    a.Main = false;
                }
            }
            account.Main = updateAccount.Main;
            account.Name = updateAccount.Name;
            account.Number = updateAccount.Number;
            account.Category = string.IsNullOrWhiteSpace(updateAccount.Category) ? null : updateAccount.Category;
            await CommitAsync();
            return (await AllAccountsAsync(new AccountQueryOptions
            {
                AccountId = updateAccount.Id
            })).FirstOrDefault();
        }

        public async Task DeleteAccountAsync(Guid accountId)
        {
            var account = await _accountRepository.AllAccounts(new AccountQueryOptions
            {
                AsNoTracking = false,
                AccountId = accountId
            }).FirstOrDefaultAsync();
            if (account != null && !account.Main)
            {
                account.DeletedAt = DateTime.UtcNow;
                _accountRepository.Update(account);
                await CommitAsync();
            }
        }
    }
}
