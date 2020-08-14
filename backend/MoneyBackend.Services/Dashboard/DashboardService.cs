using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Models.Account;
using MoneyBackend.Services.Models.Dashboard;
using MoneyBackend.Services.Pools;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Services.Dashboard
{
    public class DashboardService : BaseService
    {
        private readonly PoolService _poolService;
        private readonly AccountRepository _accountRepository;

        public DashboardService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            PoolService poolService,
            AccountRepository accountRepository)
            : base(moneyDbContext, userContext)
        {
            _poolService = poolService;
            _accountRepository = accountRepository;
        }

        public async Task<DashboardModel> DashboardModelAsync()
        {
            return new DashboardModel
            {
                Accounts = (await _accountRepository.AllAccounts(new AccountQueryOptions())
                .Include(i => i.Transactions)
                .ToArrayAsync()).Select(a => new AccountTotalsModel
                {
                    ChangedAt = a.ChangedAt,
                    CreatedAt = a.CreatedAt,
                    DeletedAt = a.DeletedAt,
                    Id = a.Id,
                    Main = a.Main,
                    Name = a.Name,
                    Number = a.Number,
                    Total = a.Transactions.Where(t => !t.DeletedAt.HasValue).Select(t => t.Amount).DefaultIfEmpty(0m).Sum()
                }),
                Pools = await _poolService.AllPoolsAsync(new PoolQueryOptions()),
                RecurringPools = await _poolService.AllRecurringPoolsAsync(new RecurringPoolQueryOptions())
            };
        }
    }
}
