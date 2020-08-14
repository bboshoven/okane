using AutoMapper;
using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;

namespace MoneyBackend.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<LoginInputModel, LoginModel>();
            CreateMap<LoginResultModel, LoginResultViewModel>();
            CreateMap<RegisterInputModel, RegisterModel>();
            CreateMap<RegisterResultModel, RegisterResultViewModel>();
        }
    }
}
