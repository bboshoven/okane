using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "pools", "recurringPools", "labels" })]
    public class PoolOverviewViewModel
    {
        [Required]
        public IEnumerable<PoolViewModel> Pools { get; set; } = Enumerable.Empty<PoolViewModel>();

        [Required]
        public IEnumerable<RecurringPoolViewModel> RecurringPools { get; set; } = Enumerable.Empty<RecurringPoolViewModel>();

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
