using System.Threading.Tasks;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Models.Dashboard;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Services.Pools
{
    public class DashboardService : BaseService
    {
        private readonly PoolService _poolService;

        public DashboardService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            PoolService poolService)
            : base(moneyDbContext, userContext)
        {
            _poolService = poolService;
        }

        public async Task<DashboardModel> DashboardModelAsync()
        {
            return new DashboardModel
            {
                Pools = await _poolService.AllPoolsAsync(new PoolQueryOptions()),
                RecurringPools = await _poolService.AllRecurringPoolsAsync(new RecurringPoolQueryOptions())
            };
        }
    }
}
