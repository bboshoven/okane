using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Constants;
using MoneyBackend.Models.Pools;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Exceptions;
using MoneyBackend.Services.Labels;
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
                RecurringPools = await AllRecurringPoolsAsync(new RecurringPoolQueryOptions { EndedAt = DateTime.UtcNow }),
                Labels = (await _labelService.AllLabelsAsync(new LabelQueryOptions())).Select(i => i.Name).ToArray()
            };
        }

        public DateTime AddRecurrenceType(
            DateTime at,
            int recurrenceQuantity,
            RecurrenceType recurrenceType)
            => recurrenceType switch
            {
                RecurrenceType.Day => at.AddDays(recurrenceQuantity),
                RecurrenceType.Week => at.AddDays(recurrenceQuantity * 7),
                RecurrenceType.Month => at.AddMonths(recurrenceQuantity),
                RecurrenceType.Year => at.AddMonths(recurrenceQuantity),
                _ => at
            };

        public DateTime FirstAfterTime(
           DateTime at,
           DateTime after,
           int recurrenceQuantity,
           RecurrenceType recurrenceType)
        {
            if (after <= at)
            {
                return at;
            }
            switch (recurrenceType)
            {
                case RecurrenceType.Day:
                    {
                        var days = (int)Math.Ceiling((after - at).TotalDays);
                        var result = at.AddDays(days);
                        if (result < after)
                        {
                            result = result.AddDays(1);
                        }
                        return result;
                    }
                case RecurrenceType.Week:
                    {
                        var factor = recurrenceQuantity * 7d;
                        var weeks = (int)Math.Ceiling((after - at).TotalDays / factor);
                        var result = at.AddDays(weeks * factor);
                        if (result < after)
                        {
                            result = result.AddDays(factor);
                        }
                        return result;
                    }
                case RecurrenceType.Month:
                    {
                        var months = (after.Year - at.Year) * 12 + after.Month - at.Month + (after.Day >= at.Day ? 0 : -1);
                        var result = at.AddMonths(months);
                        if (result < after)
                        {
                            result = result.AddMonths(1);
                        }
                        return result;
                    }
                case RecurrenceType.Year:
                    {
                        var years = (after.Year - at.Year - 1) +
                            (((after.Month > at.Month) ||
                            ((after.Month == at.Month) && (after.Day >= at.Day))) ? 1 : 0);
                        var result = at.AddYears(years);
                        if (result < after)
                        {
                            result = result.AddYears(1);
                        }
                        return result;
                    }
                default:
                    {
                        return at;
                    }
            };
        }

        public bool IsFactorOff(
           DateTime from,
           DateTime to,
           int recurrenceQuantity,
           RecurrenceType recurrenceType)
        {
            switch (recurrenceType)
            {
                case RecurrenceType.Day:
                    {
                        return ((to - from).TotalDays % recurrenceQuantity) == 0;
                    }
                case RecurrenceType.Week:
                    {
                        var factor = recurrenceQuantity * 7d;
                        return ((to - from).TotalDays % factor) == 0;
                    }
                case RecurrenceType.Month:
                    {
                        return to.Day == from.Day;
                    }
                case RecurrenceType.Year:
                    {
                        return to.Day == from.Day && to.Month == from.Month;
                    }
                default:
                    {
                        return true;
                    }
            };
        }

        public async Task GeneratePoolsAsync(DateTime? from = null, DateTime? until = null)
        {
            var today = DateTime.Now.Date;
            today = DateTime.SpecifyKind(today, DateTimeKind.Utc);
            if (!from.HasValue)
            {
                from = today.AddDays(-2);// DateTime.UtcNow.Date.AddDays(-2);
            }
            if (!until.HasValue)
            {
                until = today.AddMonths(12);// DateTime.UtcNow.Date.AddMonths(12);
            }
            var recurringPools = await _recurringPoolRepository.AllRecurringPools(new RecurringPoolQueryOptions())
                .Where(i => i.At <= until.Value)
                .Include(i => i.Pools)
                .Include(i => i.Labels)
                .ToArrayAsync();
            foreach (var recurringPool in recurringPools)
            {
                var loop = FirstAfterTime(recurringPool.At, from.Value, recurringPool.RecurrenceQuantity, recurringPool.RecurrenceType);
                while (loop <= until.Value)
                {
                    if (recurringPool.EndedAt.HasValue && loop > recurringPool.EndedAt.Value)
                    {
                        break;
                    }
                    var pool = recurringPool.Pools.FirstOrDefault(p => p.Until == loop);
                    if (pool == null)
                    {
                        // var recurringNumber = recurringPool.Pools.OrderByDescending(p => p.Until).FirstOrDefault();
                        pool = new Pool
                        {
                            Amount = recurringPool.Amount,
                            EnvironmentId = EnvironmentId,
                            Name = recurringPool.Name,
                            RecurringPoolId = recurringPool.Id,
                            Type = recurringPool.Type,
                            Until = loop
                        };
                        foreach (var poolLabel in recurringPool.Labels.Select(l => new PoolLabel
                        {
                            LabelId = l.LabelId,
                            PoolId = pool.Id
                        }))
                        {
                            pool.Labels.Add(poolLabel);
                        }
                        _poolRepository.Add(pool);
                    }
                    loop = AddRecurrenceType(loop, recurringPool.RecurrenceQuantity, recurringPool.RecurrenceType);
                }
            }
            await CommitAsync();
            await CleanupPoolsAsync();
        }

        public async Task CleanupPoolsAsync()
        {
            var recurringPools = await _recurringPoolRepository.AllRecurringPools(new RecurringPoolQueryOptions { AsNoTracking = false })
                .Include(i => i.Pools)
                .Include(i => i.Labels)
                .ToArrayAsync();
            foreach (var recurringPool in recurringPools)
            {
                foreach (var pool in recurringPool.Pools)
                {
                    if (recurringPool.EndedAt.HasValue && pool.Until > recurringPool.EndedAt.Value)
                    {
                        pool.DeletedAt = DateTime.UtcNow;
                        continue;
                    }
                    if (!IsFactorOff(recurringPool.At, pool.Until, recurringPool.RecurrenceQuantity, recurringPool.RecurrenceType))
                    {
                        pool.DeletedAt = DateTime.UtcNow;
                    }
                }
            }
            await CommitAsync();
        }

        public async Task<PoolModel> AddPoolAsync(AddPoolModel addPoolModel)
        {
            var pool = new Pool
            {
                Amount = addPoolModel.Amount,
                EnvironmentId = EnvironmentId,
                Name = addPoolModel.Name,
                //RecurringPoolId = addPoolModel.RecurringPoolId,
                ScaleStartAmount = addPoolModel.ScaleStartAmount,
                ScaleType = addPoolModel.ScaleType,
                SplitFactorQuantity = addPoolModel.SplitFactorQuantity,
                SplitQuantity = addPoolModel.SplitQuantity,
                SplitType = addPoolModel.SplitType,
                Type = addPoolModel.Type,
                Until = addPoolModel.Until,
                ClosedAt = addPoolModel.Closed ? DateTime.UtcNow : (DateTime?)null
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
                IncludeRecurringPool = null,
                IncludeClosed = null,
                AsNoTracking = false
            }).Include(i => i.Labels).FirstOrDefaultAsync();
            if (pool == null)
            {
                throw new CustomException($"No pool with Id {updatePoolModel.Id} found.");
            }
            pool.Amount = updatePoolModel.Amount;
            pool.EnvironmentId = EnvironmentId;
            pool.Name = updatePoolModel.Name;
            //pool.RecurringPoolId = updatePoolModel.RecurringPoolId;
            pool.ScaleStartAmount = updatePoolModel.ScaleStartAmount;
            pool.ScaleType = updatePoolModel.ScaleType;
            pool.SplitFactorQuantity = updatePoolModel.SplitFactorQuantity;
            pool.SplitQuantity = updatePoolModel.SplitQuantity;
            pool.SplitType = updatePoolModel.SplitType;
            pool.Type = updatePoolModel.Type;
            pool.Until = updatePoolModel.Until;
            if (pool.ClosedAt.HasValue && !updatePoolModel.Closed)
            {
                pool.ClosedAt = null;
            }
            else if (!pool.ClosedAt.HasValue && updatePoolModel.Closed)
            {
                pool.ClosedAt = DateTime.UtcNow;
            }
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
                recurringPool.DeletedAt = DateTime.UtcNow;
                _recurringPoolRepository.Update(recurringPool);
                await CommitAsync();
            }
        }

        public async Task DeletePoolAsync(Guid poolId)
        {
            var pool = await _poolRepository.AllPools(new PoolQueryOptions
            {
                AsNoTracking = false,
                IncludeRecurringPool = null,
                IncludeClosed = null,
                PoolId = poolId
            }).FirstOrDefaultAsync();
            if (pool != null)
            {
                pool.DeletedAt = DateTime.UtcNow;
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
            foreach (var label in pool.Labels.Where(l => !labels.Contains(l.LabelId)).ToArray())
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
            return (await _poolRepository
                .AllPools(poolQueryOptions)
                .Include(i => i.Labels)
                    .ThenInclude(i => i.Label)
                .Include(i => i.Transactions)
                .ToArrayAsync())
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
                    Labels = i.Labels.Select(l => l.Label.Name),
                    ClosedAt = i.ClosedAt,
                    TransactionAmount = i.Transactions.Count(t => !t.DeletedAt.HasValue) > 0
                        ? i.Transactions.Where(t => !t.DeletedAt.HasValue).Select(t => t.Amount).DefaultIfEmpty(0m).Sum()
                        : (decimal?)null
                })
                .ToArray();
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
                    Labels = i.Labels.Where(l => !l.Label.DeletedAt.HasValue).Select(l => l.Label.Name)
                })
                .ToArrayAsync();
        }
    }
}
