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
using NodaTime;

namespace MoneyBackend.Services.Pools
{
    public class PoolService : BaseService
    {
        private readonly PoolRepository _poolRepository;
        private readonly LabelService _labelService;

        public PoolService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            PoolRepository poolRepository,
            LabelService labelService)
            : base(moneyDbContext, userContext)
        {
            _poolRepository = poolRepository;
            _labelService = labelService;
        }

        public async Task<PoolOverviewModel> OverviewAsync()
        {
            return new PoolOverviewModel
            {
                Pools = await AllPoolsAsync(new PoolQueryOptions()),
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

        public async Task<PoolModel?> AddPoolAsync(AddPoolModel addPoolModel)
        {
            var pool = new Pool
            {
                Amount = addPoolModel.Amount,
                EnvironmentId = EnvironmentId,
                Name = addPoolModel.Name,
                ScaleStartAmount = addPoolModel.ScaleStartAmount,
                ScaleType = addPoolModel.ScaleType,
                Type = addPoolModel.Type,
                Period = addPoolModel.Period,
                StartsAt = addPoolModel.StartsAt,
                ClosedAt = addPoolModel.EndsAt
            };
            if (addPoolModel.Closed)
            {
                pool.ClosedAt = LocalDate.FromDateTime(DateTime.Now);
            }
            _poolRepository.Add(pool);
            await UpdateTransactionLabelsAsync(pool, addPoolModel.Labels.ToArray());
            await CommitAsync();
            try
            {
                return (await AllPoolsAsync(new PoolQueryOptions
                {
                    PoolId = pool.Id
                }))
                .FirstOrDefault();
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public async Task<PoolModel?> UpdatePoolAsync(UpdatePoolModel updatePoolModel)
        {
            var pool = await _poolRepository.AllPools(new PoolQueryOptions
            {
                PoolId = updatePoolModel.Id,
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
            pool.ScaleStartAmount = updatePoolModel.ScaleStartAmount;
            pool.ScaleType = updatePoolModel.ScaleType;
            pool.Type = updatePoolModel.Type;
            pool.StartsAt = updatePoolModel.StartsAt;
            pool.ClosedAt = updatePoolModel.EndsAt;
            pool.Period = updatePoolModel.Period;
            if (pool.ClosedAt.HasValue && !updatePoolModel.Closed)
            {
                pool.ClosedAt = null;
            }
            else if (!pool.ClosedAt.HasValue && updatePoolModel.Closed)
            {
                pool.ClosedAt = LocalDate.FromDateTime(DateTime.Now);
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

        public async Task DeletePoolAsync(Guid poolId)
        {
            var pool = await _poolRepository.AllPools(new PoolQueryOptions
            {
                AsNoTracking = false,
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
                    Type = i.Type,
                    StartsAt = i.StartsAt,
                    Period = i.Period,
                    ScaleType = i.ScaleType,
                    ScaleStartAmount = i.ScaleStartAmount,
                    Labels = i.Labels.Select(l => l.Label.Name),
                    ClosedAt = i.ClosedAt,
                    TransactionAmount = i.Transactions.Count(t => !t.DeletedAt.HasValue) > 0
                        ? i.Transactions.Where(t => !t.DeletedAt.HasValue).Select(t => t.Amount).DefaultIfEmpty(0m).Sum()
                        : (decimal?)null
                })
                .ToArray();
        }
    }
}
