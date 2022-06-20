using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Extensions.Labels;
using MoneyBackend.Models.Labels;
using MoneyBackend.Services.Labels;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("label")]
    public class LabelController : ControllerBase
    {
        private readonly ILogger<LabelController> _logger;
        private readonly LabelService _labelService;

        public LabelController(
            ILogger<LabelController> logger,
            LabelService labelService)
        {
            _logger = logger;
            _labelService = labelService;
        }

        [HttpGet("all")]
        public async Task<LabelViewModel[]> AllLabelsAsync([FromQuery] LabelQueryOptions labelQueryOptions)
        {
            return (await _labelService.AllLabelsAsync(labelQueryOptions))
                .Select(l => l.AsLabelViewModel())
                .ToArray();
        }
    }
}
