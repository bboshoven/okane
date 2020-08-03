using AutoMapper;
using MoneyBackend.Models.Labels;
using MoneyBackend.Services.Models.Labels;

namespace MoneyBackend.Profiles
{
    public class LabelProfile : Profile
    {
        public LabelProfile()
        {
            CreateMap<LabelModel, LabelViewModel>();
            CreateMap<AddOrEditLabelInputModel, AddOrEditLabelModel>();
        }
    }
}
