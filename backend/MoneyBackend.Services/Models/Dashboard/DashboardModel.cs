using System;
using MoneyBackend.Services.Models.Pools;

namespace MoneyBackend.Services.Models.Dashboard
{
    public class DashboardModel
    {
        public PoolModel[] Pools { get; set; } = Array.Empty<PoolModel>();

        public RecurringPoolModel[] RecurringPools { get; set; } = Array.Empty<RecurringPoolModel>();
    }
}
