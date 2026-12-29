using Microsoft.Extensions.DependencyInjection;
using MoneyBackend.Services.Accounts;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Common.Interfaces;
using MoneyBackend.Services.Dashboard;
using MoneyBackend.Services.Labels;
using MoneyBackend.Services.Pools;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Transactions;
using MoneyBackend.Services.Transactions.Import;
using MoneyBackend.Services.Users;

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
            services.AddScoped<AccountRepository>();
            services.AddScoped<PoolRepository>();
            services.AddScoped<LabelRepository>();

            services.AddScoped<UserService>();
            services.AddScoped<TransactionService>();
            services.AddSingleton<IBankCsvReader, RabobankCsvReader>();
            services.AddScoped<BankCsvReaderFactory>();
            services.AddScoped<TransactionImportService>();
            services.AddScoped<PoolService>();
            services.AddScoped<DashboardService>();
            services.AddScoped<LabelService>();
            services.AddScoped<AccountService>();

            return services;
        }
    }
}
