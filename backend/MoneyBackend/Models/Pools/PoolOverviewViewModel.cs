using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Pools
{
    [SwaggerSchema(Required = new[] { "pools", "labels" })]
    public class PoolOverviewViewModel
    {
        [Required]
        public IEnumerable<PoolViewModel> Pools { get; set; } = Enumerable.Empty<PoolViewModel>();

        [Required]
        public IEnumerable<string> Labels { get; set; } = Enumerable.Empty<string>();
    }
}
