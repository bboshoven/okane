using AutoMapper;
using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Profiles
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<AccountModel, AccountViewModel>();
            CreateMap<AccountTotalsModel, AccountTotalsViewModel>();
            CreateMap<UpdateAccountInputModel, UpdateAccountModel>();
            CreateMap<AddAccountInputModel, AddAccountModel>();
        }
    }
}
