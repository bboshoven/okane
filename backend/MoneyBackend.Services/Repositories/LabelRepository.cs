using System.Linq;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services.Repositories.Common;
using MoneyBackend.Services.Repositories.Options;
using MoneyBackend.Services.Repositories.Extensions;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Repositories
{
    public class LabelRepository : BaseRepository<Label>
    {
        public LabelRepository(MoneyDbContext moneyDbContext, IUserContext userContext)
            : base(moneyDbContext, userContext)
        {
        }

        public IQueryable<Label> AllLabels(LabelQueryOptions labelQueryOptions)
        {
            return All(labelQueryOptions)
                .WhereDeleted(labelQueryOptions.IncludeDeleted)
                .WhereEnvironment(CurrentUser.EnvironmentId)
                .WhereLabel(labelQueryOptions.LabelId)
                .WhereName(labelQueryOptions.Name);
        }
    }
}
