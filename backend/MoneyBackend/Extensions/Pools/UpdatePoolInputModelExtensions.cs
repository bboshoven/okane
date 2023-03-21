using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class UpdatePoolInputModelExtensions
    {
        public static UpdatePoolModel AsUpdatePoolModel(this UpdatePoolInputModel updatePoolInputModel)
        {
            return new UpdatePoolModel
            {
                Id = updatePoolInputModel.Id,
                Amount = updatePoolInputModel.Amount,
                Closed = updatePoolInputModel.Closed,
                Labels = updatePoolInputModel.Labels,
                Name = updatePoolInputModel.Name,
                ScaleStartAmount = updatePoolInputModel.ScaleStartAmount,
                ScaleType = updatePoolInputModel.ScaleType,
                StartsAt = updatePoolInputModel.StartsAt,
                EndsAt = updatePoolInputModel.EndsAt,
                Type = updatePoolInputModel.Type,
                Period = updatePoolInputModel.Period
            };
        }
    }
}
