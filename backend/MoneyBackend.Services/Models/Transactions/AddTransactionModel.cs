using System;
using System.Collections.Generic;
using System.Linq;
using MoneyBackend.Services.Models.Labels;
using NodaTime;

namespace MoneyBackend.Services.Models.Transactions
{
    public class AddTransactionModel
    {
        public decimal Amount { get; set; }

        public string Description { get; set; } = "-";

        public LocalDate? At { get; set; } = LocalDate.FromDateTime(DateTime.Now);

        public Guid? PoolId { get; set; }

        public string? DestinationAccountNumber { get; set; }

        public Guid? DestinationAccountId { get; set; }

        public Guid? AccountId { get; set; }

        public bool? ClosePool { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
