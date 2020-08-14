using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;
using MoneyBackend.Services.Users;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("user")]
    [AllowAnonymous]
    public class UserController : ControllerBase
    {
        //private readonly ILogger<AccountController> _logger;
        private readonly UserService _accountService;
        private readonly IMapper _mapper;

        public UserController(
            //ILogger<AccountController> logger,
            UserService accountService,
            IMapper mapper)
        {
            //_logger = logger;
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
    }
}
