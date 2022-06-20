using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class AddPoolInputModelExtensions
    {
        public static AddPoolModel AsAddPoolInputModel(this AddPoolInputModel addPoolInputModel)
        {
            return new AddPoolModel
            {
                Amount = addPoolInputModel.Amount,
                Closed = addPoolInputModel.Closed,
                Labels = addPoolInputModel.Labels,
                Name = addPoolInputModel.Name,
                Period = addPoolInputModel.Period,
                ScaleStartAmount = addPoolInputModel.ScaleStartAmount,
                ScaleType = addPoolInputModel.ScaleType,
                StartsAt = addPoolInputModel.StartsAt,
                EndsAt = addPoolInputModel.EndsAt,
                Type = addPoolInputModel.Type
            };
        }
    }
}
