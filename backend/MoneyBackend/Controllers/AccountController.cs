using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;
using MoneyBackend.Services.Services;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("account")]
    [AllowAnonymous]
    public class AccountController : ControllerBase
    {
        private readonly ILogger<AccountController> _logger;
        private readonly AccountService _accountService;
        private readonly IMapper _mapper;

        public AccountController(
            ILogger<AccountController> logger,
            AccountService accountService,
            IMapper mapper)
        {
            _logger = logger;
            _accountService = accountService;
            _mapper = mapper;
        }

        [HttpPost("signin")]
        public async Task<LoginResultViewModel> SignInAsync([FromBody] LoginInputModel login)
        {
            return _mapper.Map<LoginResultViewModel>(await _accountService.SignInAsync(_mapper.Map<LoginModel>(login)));
        }

        [HttpPost("register")]
        public async Task<RegisterResultViewModel> RegisterAsync([FromBody] RegisterInputModel registerInputModel)
        {
            return _mapper.Map<RegisterResultViewModel>(await _accountService.RegisterAsync(_mapper.Map<RegisterModel>(registerInputModel)));
        }

        [HttpGet("test")]
        public async Task<MoneyBackend.Models.Pools.PoolViewModel> TestAsync()
        {
            return new Models.Pools.PoolViewModel
            {
                Until = System.DateTimeOffset.Now
            };
        }
    }
}
