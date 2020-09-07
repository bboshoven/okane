using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Transactions
{
    [SwaggerSchema(Required = new[] { "id", "amount", "description", "at", "labels" })]
    public class UpdateTransactionInputModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string? Description { get; set; }

        [Required]
        public DateTimeOffset? At { get; set; } = DateTimeOffset.Now;

        public Guid? PoolId { get; set; }

        public Guid? AccountId { get; set; }

        public string? DestinationAccountNumber { get; set; }

        public Guid? DestinationAccountId { get; set; }

        public bool? ClosePool { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
