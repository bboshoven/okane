using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Services;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("transaction")]
    public class TransactionController : ControllerBase
    {
        private readonly ILogger<TransactionController> _logger;
        private readonly TransactionService _transactionService;
        private readonly IMapper _mapper;

        public TransactionController(
            ILogger<TransactionController> logger,
            TransactionService transactionService,
            IMapper mapper)
        {
            _logger = logger;
            _transactionService = transactionService;
            _mapper = mapper;
        }

        [HttpGet("all")]
        public async Task<TransactionViewModel[]> AllTransactionsAsync([FromQuery] TransactionQueryOptions transactionQueryOptions)
        {
            return _mapper.Map<TransactionModel[], TransactionViewModel[]>(await _transactionService.AllTransactionsAsync(transactionQueryOptions));
        }

        [HttpPost("add")]
        public async Task<Guid> AddTransactionAsync(AddTransactionInputModel transaction)
        {
            return await _transactionService.AddTransactionAsync(_mapper.Map<AddTransactionModel>(transaction));
        }

        [HttpPut("edit")]
        public async Task AddTransactionAsync(UpdateTransactionInputModel transaction)
        {
            await _transactionService.UpdateTransactionAsync(_mapper.Map<UpdateTransactionModel>(transaction));
        }
    }
}
