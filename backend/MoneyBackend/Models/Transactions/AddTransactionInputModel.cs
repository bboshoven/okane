using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Models.Labels;

namespace MoneyBackend.Models.Transactions
{
    public class AddTransactionInputModel
    {
        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string? Description { get; set; }

        public DateTimeOffset? At { get; set; } = DateTimeOffset.Now;

        public Guid? PoolId { get; set; }

        public Guid? AccountId { get; set; }

        public Guid? RecurringTransactionId { get; set; }

        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
