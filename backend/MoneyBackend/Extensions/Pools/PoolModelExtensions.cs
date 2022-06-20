using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class PoolModelExtensions
    {
        public static PoolViewModel AsPoolViewModel(this PoolModel poolModel)
        {
            return new PoolViewModel
            {
                Amount = poolModel.Amount,
                ChangedAt = poolModel.ChangedAt,
                ClosedAt = poolModel.ClosedAt,
                DeletedAt = poolModel.DeletedAt,
                CreatedAt = poolModel.CreatedAt,
                Id = poolModel.Id,
                Labels = poolModel.Labels,
                Name = poolModel.Name,
                ScaleStartAmount = poolModel.ScaleStartAmount,
                TransactionAmount = poolModel.TransactionAmount,
                Type = poolModel.Type,
                StartsAt = poolModel.StartsAt,
                ScaleType = poolModel.ScaleType,
                Period = poolModel.Period
            };
        }
    }
}
