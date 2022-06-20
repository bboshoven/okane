using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class UpdatePoolModelExtensions
    {
        public static UpdatePoolInputModel AsUpdatePoolInputModel(this UpdatePoolModel updatePoolModel)
        {
            return new UpdatePoolInputModel
            {
                Amount = updatePoolModel.Amount,
                Closed = updatePoolModel.Closed,
                Id = updatePoolModel.Id,
                Labels = updatePoolModel.Labels,
                Name = updatePoolModel.Name,
                ScaleStartAmount = updatePoolModel.ScaleStartAmount,
                ScaleType = updatePoolModel.ScaleType,
                StartsAt = updatePoolModel.StartsAt,
                Type = updatePoolModel.Type,
            };
        }
    }
}
