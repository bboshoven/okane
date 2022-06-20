using MoneyBackend.Extensions.Account;
using MoneyBackend.Extensions.Pools;
using MoneyBackend.Models.Dashboard;
using MoneyBackend.Services.Models.Dashboard;
using System.Linq;

namespace MoneyBackend.Extensions.Dashboard
{
    public static class DashboardModelExtensions
    {
        public static DashboardViewModel AsDashboardViewModel(this DashboardModel dashboardModel)
        {
            return new DashboardViewModel
            {
                Accounts = dashboardModel.Accounts.Select(a => a.AsAccountTotalsViewModel()),
                Pools = dashboardModel.Pools.Select(p => p.AsPoolViewModel())
            };
        }
    }
}
