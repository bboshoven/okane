using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
using System.Linq;

namespace MoneyBackend.Extensions.Pools
{
    public static class AddPoolModelExtensions
    {
        public static AddPoolInputModel AsAddPoolInputModel(this AddPoolModel addPoolModel)
        {
            return new AddPoolInputModel
            {
                Amount = addPoolModel.Amount,
                Closed = addPoolModel.Closed,
                Labels = addPoolModel.Labels,
                Name = addPoolModel.Name,
                ScaleStartAmount = addPoolModel.ScaleStartAmount,
                ScaleType = addPoolModel.ScaleType,
                StartsAt = addPoolModel.StartsAt,
                Type = addPoolModel.Type
            };
        }
    }
}
