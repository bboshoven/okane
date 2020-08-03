using AutoMapper;
using MoneyBackend.Models.Dashboard;
using MoneyBackend.Services.Models.Dashboard;

namespace MoneyBackend.Profiles
{
    public class DashboardProfile : Profile
    {
        public DashboardProfile()
        {
            CreateMap<DashboardModel, DashboardViewModel>();
        }
    }
}
