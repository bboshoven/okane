using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using System.Security.Claims;

namespace MoneyBackend.Middleware
{
    public class UserContextMiddleware
    {
        private readonly RequestDelegate _next;

        public UserContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IUserContext userContext)
        {
            httpContext = httpContext ?? throw new ArgumentNullException(nameof(httpContext));
            userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));

            if (httpContext.User.Identity.IsAuthenticated)
            {
                var environmentClaim = httpContext.User.FindFirst(MoneyClaimTypes.EnvironmentId);
                var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
                if (environmentClaim != null && !string.IsNullOrWhiteSpace(environmentClaim.Value) && Guid.TryParse(environmentClaim.Value, out var environmentId))
                {
                    userContext.EnvironmentId = environmentId;
                }
                userContext.UserId = Guid.Parse(userIdClaim.Value);
            }

            await _next(httpContext);
        }
    }
}
