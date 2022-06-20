using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class PoolOverviewViewModelExtensions
    {
        public static PoolOverviewModel AsPoolOverviewModel(this PoolOverviewViewModel poolOverviewViewModel)
        {
            return new PoolOverviewModel
            {
                Labels = poolOverviewViewModel.Labels,
                Pools = poolOverviewViewModel.Pools.Select(p => p.AsPoolModel()),
            };
        }
    }
}
