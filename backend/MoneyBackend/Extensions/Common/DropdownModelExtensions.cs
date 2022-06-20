using MoneyBackend.Models.Common;
using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Extensions.Common
{
    public static class DropdownModelExtensions
    {
        public static DropdownViewModel AsDropdownViewModel(this DropdownModel dropdownModel)
        {
            return new DropdownViewModel
            {
                Entity = dropdownModel.Entity,
                Id = dropdownModel.Id,
                Label = dropdownModel.Label
            };
        }
    }
}
