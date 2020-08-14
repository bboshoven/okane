using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using MoneyBackend.Models.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Transactions
{
    [SwaggerSchema(Required = new[] { "id", "createdAt", "changedAt", "amount", "description", "at", "labels", "accountId", "accountName", "accountNumber" })]
    public class TransactionViewModel : BaseViewModel
    {
        [Required]
        public string Description { get; set; } = "";

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTimeOffset At { get; set; }

        public Guid? PoolId { get; set; }

        public string? DestinationAccountName { get; set; }

        public string? DestinationAccountNumber { get; set; }

        public Guid? DestinationAccountId { get; set; }

        public Guid AccountId { get; set; }

        public string AccountName { get; set; } = "Unknown account name";

        public string AccountNumber { get; set; } = "Unknown account number";

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
