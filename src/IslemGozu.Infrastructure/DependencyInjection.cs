using IslemGozu.Application.Interfaces;
using IslemGozu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IslemGozu.Infrastructure;

public class
ModuleInstaller : IModuleInstaller
{
    public void Install(IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ITransactionSeeder, TransactionSeeder>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
    }
}