using AutoMapper;
using MoneyBackend.Models.Common;
using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Profiles
{
    public class CommonProfile : Profile
    {
        public CommonProfile()
        {
            CreateMap<DropdownModel, DropdownViewModel>();
        }
    }
}
