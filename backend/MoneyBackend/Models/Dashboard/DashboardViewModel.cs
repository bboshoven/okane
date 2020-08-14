using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MoneyBackend.Models.Account;
using MoneyBackend.Models.Pools;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Dashboard
{
    [SwaggerSchema(Required = new[] { "accounts", "pools", "recurringPools" })]
    public class DashboardViewModel
    {
        [Required]
        public IEnumerable<AccountTotalsViewModel> Accounts { get; set; } = Enumerable.Empty<AccountTotalsViewModel>();

        [Required]
        public IEnumerable<PoolViewModel> Pools { get; set; } = Enumerable.Empty<PoolViewModel>();

        [Required]
        public IEnumerable<RecurringPoolViewModel> RecurringPools { get; set; } = Enumerable.Empty<RecurringPoolViewModel>();
    }
}
