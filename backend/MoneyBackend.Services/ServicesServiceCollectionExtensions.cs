using Microsoft.Extensions.DependencyInjection;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Labels;
using MoneyBackend.Services.Pools;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Services;

namespace MoneyBackend.Services
{
    public static class ServicesServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUserContext, ApiUserContext>();

            services.AddScoped<TransactionRepository>();
            services.AddScoped<EnvironmentRepository>();
            services.AddScoped<UserRepository>();
            services.AddScoped<RecurringTransactionRepository>();
            services.AddScoped<PoolRepository>();
            services.AddScoped<RecurringPoolRepository>();
            services.AddScoped<LabelRepository>();

            services.AddScoped<AccountService>();
            services.AddScoped<TransactionService>();
            services.AddScoped<PoolService>();
            services.AddScoped<DashboardService>();
            services.AddScoped<LabelService>();

            return services;
        }
    }
}
