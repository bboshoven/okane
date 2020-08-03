using AutoMapper;
using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;

namespace MoneyBackend.Profiles
{
    public class PoolProfile : Profile
    {
        public PoolProfile()
        {
            CreateMap<PoolModel, PoolViewModel>();
            CreateMap<RecurringPoolModel, RecurringPoolViewModel>();
            CreateMap<AddRecurringPoolInputModel, AddRecurringPoolModel>();
            CreateMap<UpdateRecurringPoolInputModel, UpdateRecurringPoolModel>();
            CreateMap<UpdatePoolInputModel, UpdatePoolModel>();
            CreateMap<AddPoolInputModel, AddPoolModel>();
            CreateMap<PoolOverviewModel, PoolOverviewViewModel>();
        }
    }
}
