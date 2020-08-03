using System;
using MoneyBackend.Services.Repositories.Options.Common;

namespace MoneyBackend.Services.Repositories.Options
{
    public class UserQueryOptions : BaseQueryOptions
    {
        public bool? IncludeDeleted { get; set; } = false;

        public string? UserName { get; set; }
    }
}
