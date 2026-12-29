using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Extensions.Transactions;
using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Transactions;
using MoneyBackend.Services.Transactions.Import;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("transaction")]
    public class TransactionController : ControllerBase
    {
        private readonly ILogger<TransactionController> _logger;
        private readonly TransactionService _transactionService;
        private readonly TransactionImportService _transactionImportService;

        public TransactionController(
            ILogger<TransactionController> logger,
            TransactionService transactionService,
            TransactionImportService transactionImportService)
        {
            _logger = logger;
            _transactionService = transactionService;
            _transactionImportService = transactionImportService;
        }

        [HttpPost("import/{bank}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<ActionResult<TransactionImportResultViewModel>> ImportAsync(
            [FromRoute] string bank,
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file.Length is 0 or > 5 * 1024 * 1024)
            {
                return BadRequest("Provide a non-empty CSV file up to 5 MiB.");
            }

            try
            {
                using var stream = file.OpenReadStream();
                var result = await _transactionImportService.ImportAsync(bank, stream, cancellationToken);
                return result.AsTransactionImportResultViewModel();
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(ex.Message);
            }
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
