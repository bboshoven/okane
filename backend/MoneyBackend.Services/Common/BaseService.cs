using System;
using System.Threading;
using System.Threading.Tasks;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Exceptions;

namespace MoneyBackend.Services.Common
{
    public class BaseService
    {
        private readonly MoneyDbContext _moneyDbContext;

        public BaseService(MoneyDbContext moneyDbContext, IUserContext userContext)
        {
            _moneyDbContext = moneyDbContext;
            UserContext = userContext;
        }

        public IUserContext UserContext { get; }

        public Guid EnvironmentId => UserContext.EnvironmentId.HasValue ? UserContext.EnvironmentId.Value : throw new CustomException("No environment");

        /// <summary>
        /// Saves changes to database
        /// </summary>
        /// <returns></returns>
        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await _moneyDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
