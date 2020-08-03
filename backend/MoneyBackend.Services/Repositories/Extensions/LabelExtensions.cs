using System;
using System.Linq;
using MoneyBackend.Persistence.Entities;

namespace MoneyBackend.Services.Repositories.Extensions
{
    internal static class LabelExtensions
    {
        internal static IQueryable<Label> WhereDeleted(this IQueryable<Label> labels, bool? includeDeleted)
        {
            if (!includeDeleted.HasValue)
            {
                return labels;
            }
            if (includeDeleted.Value)
            {
                return labels.Where(i => i.DeletedAt.HasValue);
            }
            return labels.Where(i => !i.DeletedAt.HasValue);
        }

        internal static IQueryable<Label> WhereEnvironment(this IQueryable<Label> labels, Guid? environmentId)
        {
            if (!environmentId.HasValue)
            {
                return labels;
            }
            return labels.Where(i => i.EnvironmentId == environmentId.Value);
        }

        internal static IQueryable<Label> WhereLabel(this IQueryable<Label> labels, Guid? labelId)
        {
            if (!labelId.HasValue)
            {
                return labels;
            }
            return labels.Where(i => i.Id == labelId.Value);
        }

        internal static IQueryable<Label> WhereName(this IQueryable<Label> labels, string? name)
        {
            if (name == null)
            {
                return labels;
            }
            var loweredName = name.ToLower();
            return labels.Where(i => i.Name.ToLower() == loweredName);
        }
    }
}
