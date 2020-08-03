using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Models.Labels;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Repositories.Options;

namespace MoneyBackend.Services.Labels
{
    public class LabelService : BaseService
    {
        private readonly LabelRepository _labelRepository;

        public LabelService(
            MoneyDbContext moneyDbContext,
            IUserContext userContext,
            LabelRepository labelRepository)
            : base(moneyDbContext, userContext)
        {
            _labelRepository = labelRepository;
        }

        public async Task<LabelModel[]> AllLabelsAsync(LabelQueryOptions labelQueryOptions)
        {
            return await _labelRepository
                .AllLabels(labelQueryOptions)
                .Select(i => new LabelModel
                {
                    Id = i.Id,
                    Name = i.Name
                })
                .ToArrayAsync();
        }

        public async Task<Guid[]> AddLabels(string[] labels)
        {
            var result = new List<Guid>();
            foreach (var label in labels)
            {
                var existingLabel = (await AllLabelsAsync(new LabelQueryOptions
                {
                    Name = label
                })).FirstOrDefault();
                if (existingLabel != null)
                {
                    result.Add(existingLabel.Id);
                }
                else
                {
                    var newLabel = new Label
                    {
                        EnvironmentId = EnvironmentId,
                        Name = label
                    };
                    _labelRepository.Add(newLabel);
                    result.Add(newLabel.Id);
                }
            }
            return result.ToArray();
        }
    }
}
