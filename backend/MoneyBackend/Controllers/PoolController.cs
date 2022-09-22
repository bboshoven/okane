using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Extensions.Pools;
using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Pools;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("pool")]
    public class PoolController : ControllerBase
    {
        private readonly ILogger<PoolController> _logger;
        private readonly PoolService _poolService;

        public PoolController(
            ILogger<PoolController> logger,
            PoolService poolService)
        {
            _logger = logger;
            _poolService = poolService;
        }

        [HttpGet("overview")]
        public async Task<PoolOverviewViewModel> OverviewAsync()
        {
            return (await _poolService.OverviewAsync()).AsPoolOverviewViewModel();
        }

        [HttpGet("")]
        public async Task<PoolViewModel[]> AllPoolsAsync([FromQuery] PoolQueryOptions poolQueryOptions)
        {
            return (await _poolService.AllPoolsAsync(poolQueryOptions)).Select(i => i.AsPoolViewModel()).ToArray();
        }

        [HttpPost("add")]
        public async Task<PoolViewModel?> AddPoolAsync([FromBody] AddPoolInputModel addPoolInputModel)
        {
            var result = (await _poolService.AddPoolAsync(addPoolInputModel.AsAddPoolInputModel()))?.AsPoolViewModel();
            return result;
        }

        [HttpPut("update")]
        public async Task<PoolViewModel?> UpdatePoolAsync([FromBody] UpdatePoolInputModel updatePoolInputModel)
        {
            return (await _poolService.UpdatePoolAsync(updatePoolInputModel.AsUpdatePoolModel()))?.AsPoolViewModel();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeletePoolAsync(Guid id)
        {
            await _poolService.DeletePoolAsync(id);
            return NoContent();
        }
    }
}
