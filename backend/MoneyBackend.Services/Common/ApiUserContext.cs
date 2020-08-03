using System;
using MoneyBackend.Services.Common.Interfaces;

namespace MoneyBackend.Services.Common
{
    public class ApiUserContext : IUserContext
    {
        public Guid UserId { get; set; }
        public Guid? EnvironmentId { get; set; }
    }
}
