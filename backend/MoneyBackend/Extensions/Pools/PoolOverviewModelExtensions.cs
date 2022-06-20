using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class PoolOverviewModelExtensions
    {
        public static PoolOverviewViewModel AsPoolOverviewViewModel(this PoolOverviewModel poolOverviewModel)
        {
            return new PoolOverviewViewModel
            {
                Labels = poolOverviewModel.Labels,
                Pools = poolOverviewModel.Pools.Select(p => p.AsPoolViewModel()),
            };
        }
    }
}
