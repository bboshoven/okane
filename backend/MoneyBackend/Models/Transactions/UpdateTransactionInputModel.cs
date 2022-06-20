using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Constants;
using NodaTime;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Transactions
{
    [SwaggerSchema(Required = new[] { "id", "amount", "description", "at", "accountId", "labels" })]
    public class UpdateTransactionInputModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string? Description { get; set; }

        [Required]
        public LocalDate? At { get; set; } = LocalDate.FromDateTime(DateTime.Now);

        public Guid? PoolId { get; set; }

        [Required]
        public Guid AccountId { get; set; }

        public string? DestinationAccountNumber { get; set; }

        public Guid? DestinationAccountId { get; set; }

        public bool? ClosePool { get; set; }

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
