using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Models.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Transactions
{
    [SwaggerSchema(Required = new[] { "pools", "accounts", "labels" })]
    public class TransactionOverviewViewModel
    {
        [Required]
        public IEnumerable<DropdownViewModel> Accounts { get; set; } = Enumerable.Empty<DropdownViewModel>();

        [Required]
        public IEnumerable<DropdownViewModel> Pools { get; set; } = Enumerable.Empty<DropdownViewModel>();

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
