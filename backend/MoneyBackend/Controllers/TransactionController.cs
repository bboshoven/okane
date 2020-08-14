using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;
using MoneyBackend.Services.Pools;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Transactions;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("transaction")]
    public class TransactionController : ControllerBase
    {
        private readonly ILogger<TransactionController> _logger;
        private readonly TransactionService _transactionService;
        private readonly PoolService _poolService;
        private readonly IMapper _mapper;

        public TransactionController(
            ILogger<TransactionController> logger,
            TransactionService transactionService,
            PoolService poolService,
            IMapper mapper)
        {
            _logger = logger;
            _transactionService = transactionService;
            _poolService = poolService;
            _mapper = mapper;
        }

        [HttpGet("overview")]
        public async Task<TransactionOverviewViewModel> OverviewAsync()
        {
            return _mapper.Map<TransactionOverviewModel, TransactionOverviewViewModel>(await _transactionService.OverviewAsync());
        }

        [HttpGet("all")]
        public async Task<TransactionViewModel[]> AllTransactionsAsync([FromQuery] TransactionQueryOptions transactionQueryOptions)
        {
            return _mapper.Map<TransactionModel[], TransactionViewModel[]>(await _transactionService.AllTransactionsAsync(transactionQueryOptions));
        }

        [HttpPost("add")]
        public async Task<TransactionViewModel> AddTransactionAsync([FromBody] AddTransactionInputModel transaction)
        {
            return _mapper.Map<TransactionViewModel>(await _transactionService.AddTransactionAsync(_mapper.Map<AddTransactionModel>(transaction)));
        }

        [HttpPut("update")]
        public async Task<TransactionViewModel> UpdateTransactionAsync([FromBody] UpdateTransactionInputModel transaction)
        {
            return _mapper.Map<TransactionViewModel>(await _transactionService.UpdateTransactionAsync(_mapper.Map<UpdateTransactionModel>(transaction)));
        }

        [HttpDelete("delete/{id}")]
        public async Task DeleteTransactionAsync(Guid id)
        {
            await _transactionService.DeleteTransactionAsync(id);
        }
    }
}
