using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MoneyBackend.Models.Account;
using MoneyBackend.Services.Accounts;
using MoneyBackend.Services.Models.Account;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("account")]
    public class AccountController : ControllerBase
    {
        private readonly AccountService _accountService;
        private readonly IMapper _mapper;

        public AccountController(
            AccountService accountService,
            IMapper mapper)
        {
            _accountService = accountService;
            _mapper = mapper;
        }

        [HttpGet("all")]
        public async Task<AccountViewModel[]> AllAccountsAsync([FromQuery] AccountQueryOptions accountQueryOptions)
        {
            return _mapper.Map<AccountModel[], AccountViewModel[]>(await _accountService.AllAccountsAsync(accountQueryOptions));
        }

        [HttpPost("add")]
        public async Task<AccountViewModel> AddAccountAsync([FromBody] AddAccountInputModel account)
        {
            return _mapper.Map<AccountViewModel>(await _accountService.AddAccountAsync(_mapper.Map<AddAccountModel>(account)));
        }

        [HttpPut("update")]
        public async Task<AccountViewModel> UpdateAccountAsync([FromBody] UpdateAccountInputModel account)
        {
            return _mapper.Map<AccountViewModel>(await _accountService.UpdateAccountAsync(_mapper.Map<UpdateAccountModel>(account)));
        }

        [HttpDelete("delete/{id}")]
        public async Task DeleteAccountAsync(Guid id)
        {
            await _accountService.DeleteAccountAsync(id);
        }
    }
}
