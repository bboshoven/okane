using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyBackend.Extensions.User;
using MoneyBackend.Models.User;
using MoneyBackend.Services.Users;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("user")]
    [AllowAnonymous]
    public class UserController : ControllerBase
    {
        private readonly UserService _accountService;

        public UserController(
            UserService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("signin")]
        public async Task<LoginResultViewModel> SignInAsync([FromBody] LoginInputModel login)
        {
            return (await _accountService.SignInAsync(login.AsLoginInputModel())).AsLoginResultViewModel();
        }

        [HttpPost("register")]
        public async Task<RegisterResultViewModel> RegisterAsync([FromBody] RegisterInputModel registerInputModel)
        {
            return (await _accountService.RegisterAsync(registerInputModel.AsRegisterInputModel())).AsRegisterResultViewModel();
        }
    }
}
