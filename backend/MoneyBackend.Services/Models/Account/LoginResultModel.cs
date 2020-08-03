using System;
using System.Collections.Generic;
using MoneyBackend.Services.Models.Environments;

namespace MoneyBackend.Services.Models.Account
{
    public class LoginResultModel
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; } = "";

        public Guid CurrentEnvironmentId { get; set; }

        public string AccessToken { get; set; } = "";

        public IEnumerable<EnvironmentModel> Environments { get; set; } = Array.Empty<EnvironmentModel>();
    }
}
