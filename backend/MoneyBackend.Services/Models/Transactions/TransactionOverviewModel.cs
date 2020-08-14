using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Services.Models.Transactions
{
    public class TransactionOverviewModel
    {
        public IEnumerable<DropdownModel> Accounts { get; set; } = Enumerable.Empty<DropdownModel>();

        public IEnumerable<DropdownModel> Pools { get; set; } = Enumerable.Empty<DropdownModel>();

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
