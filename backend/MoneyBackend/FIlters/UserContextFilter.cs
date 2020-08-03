using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MoneyBackend.FIlters
{
    public class UserContextFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            context = context ?? throw new ArgumentNullException(nameof(context));
            next = next ?? throw new ArgumentNullException(nameof(next));

            var parameter = context.ActionDescriptor.Parameters.FirstOrDefault(p => p.ParameterType.GetProperties().Any(pr => pr.Name == "EnvironmentId"));
            if (parameter != null
                && context.ActionArguments.ContainsKey(parameter.Name))
            {
                var item = context.ActionArguments[parameter.Name] as dynamic;
                item.EnvironmentId = Guid.NewGuid();
            }
            await next();
        }
    }
}
