using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Models.Pools;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Exceptions;
using MoneyBackend.Services.Labels;
using MoneyBackend.Services.Models.Labels;
using MoneyBackend.Services.Models.Pools;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Services.Pools
{
    public class PoolService : BaseService
    {
        private readonly PoolRepository _poolRepository;
        private readonly RecurringPoolRepository _recurringPoolRepository;
        private readonly LabelService _labelService;

        public PoolService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            PoolRepository poolRepository,
            RecurringPoolRepository recurringPoolRepository,
            LabelService labelService)
            : base(moneyDbContext, userContext)
        {
            _poolRepository = poolRepository;
            _recurringPoolRepository = recurringPoolRepository;
            _labelService = labelService;
        }

        public async Task<PoolOverviewModel> OverviewAsync()
        {
            return new PoolOverviewModel
            {
                Pools = await AllPoolsAsync(new PoolQueryOptions()),
                RecurringPools = await AllRecurringPoolsAsync(new RecurringPoolQueryOptions()),
                Labels = (await _labelService.AllLabelsAsync(new LabelQueryOptions())).Select(i => i.Name).ToArray()
            };
        }

        public async Task<PoolModel> AddPoolAsync(AddPoolModel addPoolModel)
        {
            var pool = new Pool
            {
                Amount = addPoolModel.Amount,
                EnvironmentId = EnvironmentId,
                Name = addPoolModel.Name,
                RecurringPoolId = addPoolModel.RecurringPoolId,
                ScaleStartAmount = addPoolModel.ScaleStartAmount,
                ScaleType = addPoolModel.ScaleType,
                SplitFactorQuantity = addPoolModel.SplitFactorQuantity,
                SplitQuantity = addPoolModel.SplitQuantity,
                SplitType = addPoolModel.SplitType,
                Type = addPoolModel.Type,
                Until = addPoolModel.Until
            };
            _poolRepository.Add(pool);
            await UpdateTransactionLabelsAsync(pool, addPoolModel.Labels.ToArray());
            await CommitAsync();
            return (await AllPoolsAsync(new PoolQueryOptions
            {
                PoolId = pool.Id
            }))
            .FirstOrDefault();
        }

        public async Task<PoolModel> UpdatePoolAsync(UpdatePoolModel updatePoolModel)
        {
            var pool = await _poolRepository.AllPools(new PoolQueryOptions
            {
                PoolId = updatePoolModel.Id,
                AsNoTracking = false
            }).Include(i => i.Labels).FirstOrDefaultAsync();
            if (pool == null)
            {
                throw new CustomException($"No pool with Id {updatePoolModel.Id} found.");
            }
            pool.Amount = updatePoolModel.Amount;
            pool.EnvironmentId = EnvironmentId;
            pool.Name = updatePoolModel.Name;
            pool.RecurringPoolId = updatePoolModel.RecurringPoolId;
            pool.ScaleStartAmount = updatePoolModel.ScaleStartAmount;
            pool.ScaleType = updatePoolModel.ScaleType;
            pool.SplitFactorQuantity = updatePoolModel.SplitFactorQuantity;
            pool.SplitQuantity = updatePoolModel.SplitQuantity;
            pool.SplitType = updatePoolModel.SplitType;
            pool.Type = updatePoolModel.Type;
            pool.Until = updatePoolModel.Until;
            _poolRepository.Update(pool);
            await UpdateTransactionLabelsAsync(pool, updatePoolModel.Labels.ToArray());
            await CommitAsync();
            return (await AllPoolsAsync(new PoolQueryOptions
            {
                PoolId = pool.Id
            }))
            .FirstOrDefault();
        }

        public async Task<RecurringPoolModel> AddRecurringPoolAsync(AddRecurringPoolModel addRecurringPoolModel)
        {
            var recurringPool = new RecurringPool
            {
                Amount = addRecurringPoolModel.Amount,
                At = addRecurringPoolModel.At,
                EndedAt = addRecurringPoolModel.EndedAt,
                EnvironmentId = EnvironmentId,
                Name = addRecurringPoolModel.Name,
                RecurrenceQuantity = addRecurringPoolModel.RecurrenceQuantity,
                RecurrenceType = addRecurringPoolModel.RecurrenceType,
                Type = addRecurringPoolModel.Type
            };
            _recurringPoolRepository.Add(recurringPool);
            await UpdateTransactionLabelsAsync(recurringPool, addRecurringPoolModel.Labels.ToArray());
            await CommitAsync();
            return (await AllRecurringPoolsAsync(new RecurringPoolQueryOptions
            {
                RecurringPoolId = recurringPool.Id
            }))
            .FirstOrDefault();
        }

        public async Task DeleteRecurringPoolAsync(Guid recurringPoolId)
        {
            var recurringPool = await _recurringPoolRepository.AllRecurringPools(new RecurringPoolQueryOptions
            {
                AsNoTracking = false,
                RecurringPoolId = recurringPoolId
            }).FirstOrDefaultAsync();
            if (recurringPool != null)
            {
                recurringPool.DeletedAt = DateTimeOffset.Now;
                _recurringPoolRepository.Update(recurringPool);
                await CommitAsync();
            }
        }

        public async Task DeletePoolAsync(Guid poolId)
        {
            var pool = await _poolRepository.AllPools(new PoolQueryOptions
            {
                AsNoTracking = false,
                PoolId = poolId
            }).FirstOrDefaultAsync();
            if (pool != null)
            {
                pool.DeletedAt = DateTimeOffset.Now;
                _poolRepository.Update(pool);
                await CommitAsync();
            }
        }

        public async Task<RecurringPoolModel> UpdateRecurringPoolAsync(UpdateRecurringPoolModel updateRecurringPoolModel)
        {
            var recurringPool = await _recurringPoolRepository.AllRecurringPools(new RecurringPoolQueryOptions
            {
                RecurringPoolId = updateRecurringPoolModel.Id,
                AsNoTracking = false
            }).Include(i => i.Labels).FirstOrDefaultAsync();
            if (recurringPool == null)
            {
                throw new CustomException($"No recurring pool with Id {updateRecurringPoolModel.Id} found.");
            }
            recurringPool.Amount = updateRecurringPoolModel.Amount;
            recurringPool.At = updateRecurringPoolModel.At;
            recurringPool.EndedAt = updateRecurringPoolModel.EndedAt;
            recurringPool.EnvironmentId = EnvironmentId;
            recurringPool.Name = updateRecurringPoolModel.Name;
            recurringPool.RecurrenceQuantity = updateRecurringPoolModel.RecurrenceQuantity;
            recurringPool.RecurrenceType = updateRecurringPoolModel.RecurrenceType;
            recurringPool.Type = updateRecurringPoolModel.Type;
            _recurringPoolRepository.Update(recurringPool);
            await UpdateTransactionLabelsAsync(recurringPool, updateRecurringPoolModel.Labels.ToArray());
            await CommitAsync();
            return (await AllRecurringPoolsAsync(new RecurringPoolQueryOptions
            {
                RecurringPoolId = recurringPool.Id
            }))
            .FirstOrDefault();
        }

        public async Task UpdateTransactionLabelsAsync(RecurringPool recurringPool, string[] labelModels)
        {
            var labels = await _labelService.AddLabels(labelModels);
            foreach (var label in recurringPool.Labels.Where(l => !labels.Contains(l.LabelId)))
            {
                recurringPool.Labels.Remove(label);
            }
            foreach (var label in labels)
            {
                if (!recurringPool.Labels.Any(i => i.LabelId == label))
                {
                    recurringPool.Labels.Add(new RecurringPoolLabel
                    {
                        RecurringPoolId = recurringPool.Id,
                        LabelId = label
                    });
                }
            }
        }

        public async Task UpdateTransactionLabelsAsync(Pool pool, string[] labelModels)
        {
            var labels = await _labelService.AddLabels(labelModels);
            foreach (var label in pool.Labels.Where(l => !labels.Contains(l.LabelId)))
            {
                pool.Labels.Remove(label);
            }
            foreach (var label in labels)
            {
                if (!pool.Labels.Any(i => i.LabelId == label))
                {
                    pool.Labels.Add(new PoolLabel
                    {
                        PoolId = pool.Id,
                        LabelId = label
                    });
                }
            }
        }

        public async Task<PoolModel[]> AllPoolsAsync(PoolQueryOptions poolQueryOptions)
        {
            return await _poolRepository
                .AllPools(poolQueryOptions)
                .Include(i => i.Labels)
                    .ThenInclude(i => i.Label)
                .Select(i => new PoolModel
                {
                    Amount = i.Amount,
                    ChangedAt = i.ChangedAt,
                    CreatedAt = i.CreatedAt,
                    DeletedAt = i.DeletedAt,
                    Id = i.Id,
                    Name = i.Name,
                    RecurringPoolId = i.RecurringPoolId,
                    Type = i.Type,
                    Until = i.Until,
                    ScaleType = i.ScaleType,
                    SplitFactorQuantity = i.SplitFactorQuantity,
                    SplitQuantity = i.SplitQuantity,
                    SplitType = i.SplitType,
                    ScaleStartAmount = i.ScaleStartAmount,
                    Labels = i.Labels.Select(l => l.Label.Name)
                })
                .ToArrayAsync();
        }

        public async Task<RecurringPoolModel[]> AllRecurringPoolsAsync(RecurringPoolQueryOptions recurringPoolQueryOptions)
        {
            return await _recurringPoolRepository
                .AllRecurringPools(recurringPoolQueryOptions)
                .Include(i => i.Labels)
                    .ThenInclude(i => i.Label)
                .Select(i => new RecurringPoolModel
                {
                    At = i.At,
                    Amount = i.Amount,
                    ChangedAt = i.ChangedAt,
                    CreatedAt = i.CreatedAt,
                    DeletedAt = i.DeletedAt,
                    EndedAt = i.EndedAt,
                    Id = i.Id,
                    Name = i.Name,
                    RecurrenceQuantity = i.RecurrenceQuantity,
                    RecurrenceType = i.RecurrenceType,
                    Type = i.Type,
                    Labels = i.Labels.Select(l => l.Label.Name)
                })
                .ToArrayAsync();
        }
    }
}
