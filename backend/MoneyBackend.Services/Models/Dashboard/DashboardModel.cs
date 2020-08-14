using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Services.Models.Account;
using MoneyBackend.Services.Models.Pools;

namespace MoneyBackend.Services.Models.Dashboard
{
    public class DashboardModel
    {
        public IEnumerable<AccountTotalsModel> Accounts { get; set; } = Enumerable.Empty<AccountTotalsModel>();

        public IEnumerable<PoolModel> Pools { get; set; } = Enumerable.Empty<PoolModel>();

        public IEnumerable<RecurringPoolModel> RecurringPools { get; set; } = Enumerable.Empty<RecurringPoolModel>();
    }
}
