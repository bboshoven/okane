using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MoneyBackend.Extensions.Account;
using MoneyBackend.Models.Account;
using MoneyBackend.Services.Accounts;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("account")]
    public class AccountController : ControllerBase
    {
        private readonly AccountService _accountService;

        public AccountController(
            AccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("")]
        public async Task<AccountViewModel[]> AllAccountsAsync([FromQuery] AccountQueryOptions accountQueryOptions)
        {
            return (await _accountService.AllAccountsAsync(accountQueryOptions))
                .Select(i => i.AsAccountViewModel())
                .ToArray();
        }

        [HttpPost("add")]
        public async Task<AccountViewModel?> AddAccountAsync([FromBody] AddAccountInputModel account)
        {
            return (await _accountService.AddAccountAsync(account.AsAddAccountModel()))?.AsAccountViewModel();
        }

        [HttpPut("update")]
        public async Task<AccountViewModel?> UpdateAccountAsync([FromBody] UpdateAccountInputModel account)
        {
            return (await _accountService.UpdateAccountAsync(account.AsUpdateAccountModel()))?.AsAccountViewModel();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteAccountAsync(Guid id)
        {
            await _accountService.DeleteAccountAsync(id);
            return NoContent();
        }
    }
}
