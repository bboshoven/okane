using AutoMapper;
using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Profiles
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<LoginInputModel, LoginModel>();
            CreateMap<LoginResultModel, LoginResultViewModel>();
            CreateMap<RegisterInputModel, RegisterModel>();
            CreateMap<RegisterResultModel, RegisterResultViewModel>();
        }
    }
}
