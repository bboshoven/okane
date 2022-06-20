using MoneyBackend.Extensions.Account;
using MoneyBackend.Extensions.Pools;
using MoneyBackend.Models.Account;
using MoneyBackend.Models.Dashboard;
using MoneyBackend.Services.Models.Account;
using MoneyBackend.Services.Models.Dashboard;
using System.Linq;

namespace MoneyBackend.Extensions.Dashboard
{
    public static class DashboardViewModelExtensions
    {
        public static DashboardModel AsDashboardModel(this DashboardViewModel dashboardViewModel)
        {
            return new DashboardModel
            {
                Accounts = dashboardViewModel.Accounts.Select(a => a.AsAccountTotalsModel()),
                Pools = dashboardViewModel.Pools.Select(p => p.AsPoolModel())
            };
        }
    }
}
