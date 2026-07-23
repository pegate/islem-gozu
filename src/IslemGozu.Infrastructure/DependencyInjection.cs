using IslemGozu.Application.Interfaces;
using IslemGozu.Infrastructure.Ai;
using IslemGozu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IslemGozu.Infrastructure;

public class ModuleInstaller : IModuleInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        // ---- Veritabani ----
        var connectionString = configuration.GetConnectionString("DefaultConnection")!;

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ITransactionSeeder, TransactionSeeder>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();

        // ---- AI (NVIDIA, OpenAI-uyumlu) ----
        var apiKey = configuration["Nvidia:ApiKey"]!;
        var baseUrl = configuration["Nvidia:BaseUrl"]!;
        var model = configuration["Nvidia:Model"]!;

        services.AddSingleton<IChatClient>(_ =>
            new OpenAI.OpenAIClient(
                new System.ClientModel.ApiKeyCredential(apiKey),
                new OpenAI.OpenAIClientOptions { Endpoint = new Uri(baseUrl) })
            .GetChatClient(model)
            .AsIChatClient()
            .AsBuilder()
            .UseFunctionInvocation()
            .Build());

        services.AddScoped<IFraudAiAnalyzer, NvidiaFraudAiAnalyzer>();
    }
}