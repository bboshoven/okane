using MoneyBackend.Models.Common;
using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Extensions.Common
{
    public static class DropdownViewModelExtensions
    {
        public static DropdownModel AsDropdownModel(this DropdownViewModel dropdownViewModel)
        {
            return new DropdownModel
            {
                Entity = dropdownViewModel.Entity,
                Id = dropdownViewModel.Id,
                Label = dropdownViewModel.Label
            };
        }
    }
}
