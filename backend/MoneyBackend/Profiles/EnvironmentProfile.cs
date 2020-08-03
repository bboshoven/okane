using AutoMapper;
using MoneyBackend.Models.Environment;
using MoneyBackend.Services.Models.Environments;

namespace MoneyBackend.Profiles
{
    public class EnvironmentProfile : Profile
    {
        public EnvironmentProfile()
        {
            CreateMap<EnvironmentModel, EnvironmentViewModel>();
        }
    }
}
