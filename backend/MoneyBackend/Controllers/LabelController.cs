using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Models.Labels;
using MoneyBackend.Services.Labels;
using MoneyBackend.Services.Models.Labels;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("label")]
    public class LabelController : ControllerBase
    {
        private readonly ILogger<LabelController> _logger;
        private readonly LabelService _labelService;
        private readonly IMapper _mapper;

        public LabelController(
            ILogger<LabelController> logger,
            LabelService labelService,
            IMapper mapper)
        {
            _logger = logger;
            _labelService = labelService;
            _mapper = mapper;
        }

        [HttpGet("all")]
        public async Task<LabelViewModel[]> AllLabelsAsync([FromQuery] LabelQueryOptions labelQueryOptions)
        {
            return _mapper.Map<LabelModel[], LabelViewModel[]>(await _labelService.AllLabelsAsync(labelQueryOptions));
        }
    }
}
