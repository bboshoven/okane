using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MoneyBackend.Models.Environment;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.Account
{
    [SwaggerSchema(Required = new[] { "userId", "userName", "currentEnvironmentId", "accessToken", "environments" })]
    public class LoginResultViewModel
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string UserName { get; set; } = "";

        [Required]
        public Guid CurrentEnvironmentId { get; set; }

        [Required]
        public string AccessToken { get; set; } = "";

        [Required]
        public IEnumerable<EnvironmentViewModel> Environments { get; set; } = Array.Empty<EnvironmentViewModel>();
    }
}
