using System;
using MoneyBackend.Persistence.Context;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Models.User;
using Microsoft.AspNetCore.Identity;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using MoneyBackend.Services.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Models.Environments;

namespace MoneyBackend.Services.Users
{
    public class UserService : BaseService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IUserClaimsPrincipalFactory<User> _userClaimsPrincipalFactory;
        private readonly UserRepository _userRepository;
        private readonly EnvironmentRepository _environmentRepository;
        private readonly IOptionsSnapshot<JwtSettings> _jwtSettings;

        public UserService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IUserClaimsPrincipalFactory<User> userClaimsPrincipalFactory,
            UserRepository userRepository,
            EnvironmentRepository environmentRepository,
            IOptionsSnapshot<JwtSettings> jwtSettings)
            : base(moneyDbContext, userContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userClaimsPrincipalFactory = userClaimsPrincipalFactory;
            _userRepository = userRepository;
            _environmentRepository = environmentRepository;
            _jwtSettings = jwtSettings;
        }

        public async Task<LoginResultModel> SignInAsync(LoginModel login)
        {
            if (login.UserName == null) { throw new CustomException("Username is not given.", "username"); }
            if (login.Password == null) { throw new CustomException("Password is not given.", "password"); }
            var user = await _userRepository.AllUsers(new Repositories.Options.UserQueryOptions
            {
                UserName = login.UserName,
                AsNoTracking = false
            })
            .Include(u => u.Environments)
            .FirstOrDefaultAsync();
            if (user == null) { throw new CustomException("User is not found."); };
            var result = await _signInManager.CheckPasswordSignInAsync(user, login.Password, lockoutOnFailure: false);
            if (result?.Succeeded == true)
            {
                var environment = user.Environments.First();
                return new LoginResultModel
                {
                    UserId = user.Id,
                    CurrentEnvironmentId = environment.Id,
                    Environments = user.Environments.Where(e => !e.DeletedAt.HasValue).Select(i => new EnvironmentModel
                    {
                        Id = i.Id,
                        Company = i.Company,
                        Purpose = i.Purpose,
                        ChangedAt = i.ChangedAt,
                        CreatedAt = i.CreatedAt
                    }),
                    UserName = user.UserName,
                    AccessToken = await CreateAccessTokenAsync(user)
                };
            }
            throw new CustomException("Login failed");
        }

        public async Task<RegisterResultModel> RegisterAsync(RegisterModel registerModel)
        {
            if (registerModel.UserName == null) { throw new CustomException("Username is not given.", "username"); }
            if (registerModel.Password == null) { throw new CustomException("Password is not given.", "password"); }
            if (registerModel.RepeatPassword == null) { throw new CustomException("Password (repeat) is not given.", "passwordrepeat"); }
            if (registerModel.RepeatPassword != registerModel.Password) { throw new CustomException("Passwords are not equal.", "password"); }
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = registerModel.UserName,
                UserName = registerModel.UserName,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            var registerUserResult = await _userManager.CreateAsync(user, registerModel.Password);
            if (registerUserResult?.Succeeded == true)
            {
                var environment = new Persistence.Entities.Environment
                {
                    Purpose = $"Environment for {registerModel.UserName}",
                    UserId = user.Id
                };
                await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim(MoneyClaimTypes.EnvironmentId, environment.Id.ToString()));
                _environmentRepository.Add(environment);
                await CommitAsync();
                return new RegisterResultModel
                {
                    UserId = user.Id
                };
            }
            throw new CustomException($"Register failed {registerUserResult?.Errors.Select(e => e.Description).Aggregate((s, i) => $"{s}, {i}")}");
        }

        public async Task<string> CreateAccessTokenAsync(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = await _userClaimsPrincipalFactory.CreateAsync(user);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtSettings.Value.Issuer,
                Subject = new System.Security.Claims.ClaimsIdentity(principal.Claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Value.SecretKey)),
                    SecurityAlgorithms.HmacSha256)
            };
            var token = tokenHandler.CreateJwtSecurityToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
