using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class PoolViewModelExtensions
    {
        public static PoolModel AsPoolModel(this PoolViewModel poolViewModel)
        {
            return new PoolModel
            {
                Amount = poolViewModel.Amount,
                ChangedAt = poolViewModel.ChangedAt,
                ClosedAt = poolViewModel.ClosedAt,
                DeletedAt = poolViewModel.DeletedAt,
                CreatedAt = poolViewModel.CreatedAt,
                Id = poolViewModel.Id,
                Labels = poolViewModel.Labels,
                Name = poolViewModel.Name,
                ScaleStartAmount = poolViewModel.ScaleStartAmount,
                TransactionAmount = poolViewModel.TransactionAmount,
                Type = poolViewModel.Type,
                StartsAt = poolViewModel.StartsAt,
                ScaleType = poolViewModel.ScaleType
            };
        }
    }
}
