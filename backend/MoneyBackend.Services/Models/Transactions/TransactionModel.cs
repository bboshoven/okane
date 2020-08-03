using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Services.Models.Transactions
{
    public class TransactionModel : BaseModel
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
