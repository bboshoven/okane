using MoneyBackend.Models.Environment;
using MoneyBackend.Services.Models.Environments;

namespace MoneyBackend.Extensions.User
{
    public static class EnvironmentModelExtensions
    {
        public static EnvironmentViewModel AsEnvironmentViewModel(this EnvironmentModel environmentModel)
        {
            return new EnvironmentViewModel
            {
                ChangedAt = environmentModel.ChangedAt,
                Company = environmentModel.Company,
                CreatedAt = environmentModel.CreatedAt,
                DeletedAt = environmentModel.DeletedAt,
                Id = environmentModel.Id,
                Purpose = environmentModel.Purpose,
            };
        }
    }
}
