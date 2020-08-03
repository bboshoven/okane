using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MoneyBackend.Models.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Transactions
{
    [SwaggerSchema("")]
    public class TransactionViewModel : BaseViewModel
    {
        public string Description { get; set; } = "";

        public decimal Amount { get; set; }

        public DateTimeOffset At { get; set; }

        public int? Recurrence { get; set; }

        public Guid? PoolId { get; set; }

        public Guid? RecurringTransactionId { get; set; }

        public Guid? AccountId { get; set; }

        public string? AccountName { get; set; }

        public string? AccountNumber { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
