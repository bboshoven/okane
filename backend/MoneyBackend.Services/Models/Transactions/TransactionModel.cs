using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Services.Models.Common;
using NodaTime;

namespace MoneyBackend.Services.Models.Transactions
{
    public class TransactionModel : BaseModel
    {
        public string Description { get; set; } = "";

        public decimal Amount { get; set; }

        public LocalDate At { get; set; }

        public Guid? PoolId { get; set; }

        public string? DestinationAccountName { get; set; }

        public string? DestinationAccountNumber { get; set; }

        public Guid? DestinationAccountId { get; set; }

        public string? DestinationAccountCategory { get; set; }

        public Guid AccountId { get; set; }

        public string? AccountName { get; set; }

        public string? AccountNumber { get; set; }

        public string? AccountCategory { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
