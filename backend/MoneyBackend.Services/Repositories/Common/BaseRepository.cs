using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Repositories.Options.Common;

namespace MoneyBackend.Services.Repositories.Common
{
    public class BaseRepository<T>
        where T : class
    {
        private readonly MoneyDbContext _moneyDbContext;

        public BaseRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
        {
            _moneyDbContext = moneyDbContext;
            CurrentUser = userContext;
        }

        public IUserContext CurrentUser { get; }

        public DbSet<T> Set => _moneyDbContext.Set<T>();

        public IQueryable<T> All(BaseQueryOptions baseQueryOptions) => baseQueryOptions.AsNoTracking
            ? _moneyDbContext.Set<T>().AsNoTracking()
            : _moneyDbContext.Set<T>();

        public void Update(T entity, bool isTracked = true)
        {
            if (entity is EntityBase entityBase)
            {
                entityBase.ChangedAt = DateTimeOffset.Now;
            }
            if (!isTracked)
            {
                _moneyDbContext.Set<T>().Attach(entity);
            }
            _moneyDbContext.Set<T>().Update(entity);
        }

        public void Remove(T entity, bool isTracked = true)
        {
            if (!isTracked)
            {
                _moneyDbContext.Set<T>().Attach(entity);
            }
            _moneyDbContext.Set<T>().Remove(entity);
        }

        public void Add(T entity, bool isTracked = true)
        {
            if (!isTracked)
            {
                _moneyDbContext.Set<T>().Attach(entity);
            }
            _moneyDbContext.Set<T>().Add(entity);
        }
    }
}
