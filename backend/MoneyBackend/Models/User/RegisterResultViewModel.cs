using System;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace MoneyBackend.Models.User
{
    [SwaggerSchema(Required = new[] { "userId" })]
    public class RegisterResultViewModel
    {
        [Required]
        public Guid UserId { get; set; }
    }
}
