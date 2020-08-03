using System;

namespace MoneyBackend.Services.Common.Interfaces
{
    public interface IUserContext
    {
        Guid UserId { get; set; }
        Guid? EnvironmentId { get; set; }
    }
}
