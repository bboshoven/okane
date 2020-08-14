using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Models.Common;
using MoneyBackend.Models.Pools;
using MoneyBackend.Services.Models.Pools;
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
        private readonly IMapper _mapper;

        public PoolController(
            ILogger<PoolController> logger,
            PoolService poolService,
            IMapper mapper)
        {
            _logger = logger;
            _poolService = poolService;
            _mapper = mapper;
        }

        [HttpGet("overview")]
        public async Task<PoolOverviewViewModel> OverviewAsync()
        {
            return _mapper.Map<PoolOverviewModel, PoolOverviewViewModel>(await _poolService.OverviewAsync());
        }

        [HttpGet("generate")]
        public async Task GeneratePoolsAsync(DateTimeOffset? from = null, DateTimeOffset? until = null)
        {
            await _poolService.GeneratePoolsAsync(from, until);
        }

        [HttpGet("recurring/all")]
        public async Task<RecurringPoolViewModel[]> AllPoolsAsync([FromQuery] RecurringPoolQueryOptions recurringPoolQueryOptions)
        {
            return _mapper.Map<RecurringPoolModel[], RecurringPoolViewModel[]>(await _poolService.AllRecurringPoolsAsync(recurringPoolQueryOptions));
        }

        [HttpGet("all")]
        public async Task<PoolViewModel[]> AllPoolsAsync([FromQuery] PoolQueryOptions poolQueryOptions)
        {
            return _mapper.Map<PoolModel[], PoolViewModel[]>(await _poolService.AllPoolsAsync(poolQueryOptions));
        }

        [HttpPost("add")]
        public async Task<PoolViewModel> AddPoolAsync([FromBody] AddPoolInputModel addPoolInputModel)
        {
            return _mapper.Map<PoolViewModel>(await _poolService.AddPoolAsync(_mapper.Map<AddPoolModel>(addPoolInputModel)));
        }

        [HttpPut("update")]
        public async Task<PoolViewModel> UpdatePoolAsync([FromBody] UpdatePoolInputModel updatePoolInputModel)
        {
            return _mapper.Map<PoolViewModel>(await _poolService.UpdatePoolAsync(_mapper.Map<UpdatePoolModel>(updatePoolInputModel)));
        }

        [HttpPost("recurring/add")]
        public async Task<RecurringPoolViewModel> AddRecurringPoolAsync([FromBody] AddRecurringPoolInputModel addRecurringPoolInputModel)
        {
            var result = await _poolService.AddRecurringPoolAsync(_mapper.Map<AddRecurringPoolModel>(addRecurringPoolInputModel));
            return _mapper.Map<RecurringPoolViewModel>(result);
        }

        [HttpPut("recurring/update")]
        public async Task<RecurringPoolViewModel> UpdateRecurringPoolAsync([FromBody] UpdateRecurringPoolInputModel updateRecurringPoolInputModel)
        {
            return _mapper.Map<RecurringPoolViewModel>(await _poolService.UpdateRecurringPoolAsync(_mapper.Map<UpdateRecurringPoolModel>(updateRecurringPoolInputModel)));
        }

        [HttpDelete("recurring/delete/{id}")]
        public async Task DeleteRecurringPoolAsync(Guid id)
        {
            await _poolService.DeleteRecurringPoolAsync(id);
        }

        [HttpDelete("delete/{id}")]
        public async Task DeletePoolAsync(Guid id)
        {
            await _poolService.DeletePoolAsync(id);
        }
    }
}
