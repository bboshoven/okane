using MoneyBackend.Models.Labels;
using MoneyBackend.Services.Models.Labels;

namespace MoneyBackend.Extensions.Labels
{
    public static class LabelViewModelExtensions
    {
        public static LabelModel AsLabelModel(this LabelViewModel labelViewModel)
        {
            return new LabelModel
            {
                Id = labelViewModel.Id,
                Name = labelViewModel.Name
            };
        }
    }
}
