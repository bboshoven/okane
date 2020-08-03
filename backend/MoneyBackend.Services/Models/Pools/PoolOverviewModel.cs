using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Services.Models.Labels;

namespace MoneyBackend.Services.Models.Pools
{
    public class PoolOverviewModel
    {
        public IEnumerable<PoolModel> Pools { get; set; } = Enumerable.Empty<PoolModel>();

        public IEnumerable<RecurringPoolModel> RecurringPools { get; set; } = Enumerable.Empty<RecurringPoolModel>();

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
