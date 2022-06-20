using MoneyBackend.Models.Labels;
using MoneyBackend.Services.Models.Labels;

namespace MoneyBackend.Extensions.Labels
{
    public static class LabelModelExtensions
    {
        public static LabelViewModel AsLabelViewModel(this LabelModel labelModel)
        {
            return new LabelViewModel
            {
                Id = labelModel.Id,
                Name = labelModel.Name
            };
        }
    }
}
