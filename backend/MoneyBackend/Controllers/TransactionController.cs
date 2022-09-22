using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Extensions.Transactions;
using MoneyBackend.Models.Transactions;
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

        public TransactionController(
            ILogger<TransactionController> logger,
            TransactionService transactionService)
        {
            _logger = logger;
            _transactionService = transactionService;
        }

        [HttpGet("overview")]
        public async Task<TransactionOverviewViewModel> OverviewAsync()
        {
            return (await _transactionService.OverviewAsync()).AsTransactionOverviewViewModel();
        }

        [HttpGet("")]
        public async Task<TransactionViewModel[]> AllTransactionsAsync([FromQuery] TransactionQueryOptions transactionQueryOptions)
        {
            return (await _transactionService.AllTransactionsAsync(transactionQueryOptions))
                .Select(t => t.AsTransactionViewModel())
                .ToArray();
        }

        [HttpPost("add")]
        public async Task<TransactionViewModel?> AddTransactionAsync([FromBody] AddTransactionInputModel transaction)
        {
            return (await _transactionService.AddTransactionAsync(transaction.AsAddTransactionModel()))?.AsTransactionViewModel();
        }

        [HttpPut("update")]
        public async Task<TransactionViewModel?> UpdateTransactionAsync([FromBody] UpdateTransactionInputModel transaction)
        {
            return (await _transactionService.UpdateTransactionAsync(transaction.AsUpdateTransactionModel()))?.AsTransactionViewModel();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteTransactionAsync(Guid id)
        {
            await _transactionService.DeleteTransactionAsync(id);
            return NoContent();
        }
    }
}
