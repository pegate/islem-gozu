using IslemGozu.Application.Interfaces;
using IslemGozu.Infrastructure;
using IslemGozu.Application.Rules;
using IslemGozu.Application.Services;
using Microsoft.Extensions.AI;
using IslemGozu.Infrastructure.Ai;

var builder = WebApplication.CreateBuilder(args);

// Infrastructure'ı kur (veritabanı bağlantısı orada yapılıyor)
IModuleInstaller installer = new ModuleInstaller();
installer.Install(
    builder.Services,
    builder.Configuration.GetConnectionString("DefaultConnection")!);
// Fraud kurallari - yeni kural eklerken sadece buraya bir satir eklenecek
builder.Services.AddScoped<IFraudRule, DifferentCountryRule>();
builder.Services.AddScoped<IFraudRule, HighAmountRule>();
builder.Services.AddScoped<IFraudRule, RapidTransactionRule>();

builder.Services.AddScoped<IRuleEngine, RuleEngine>();
builder.Services.AddScoped<IFraudAnalysisService, FraudAnalysisService>();

// ---- AI katmanı: NVIDIA (OpenAI-uyumlu) ----
var nvidiaApiKey = builder.Configuration["Nvidia:ApiKey"]!;
var nvidiaBaseUrl = builder.Configuration["Nvidia:BaseUrl"]!;
var nvidiaModel = builder.Configuration["Nvidia:Model"]!;

builder.Services.AddSingleton<IChatClient>(_ =>
    new OpenAI.OpenAIClient(
        new System.ClientModel.ApiKeyCredential(nvidiaApiKey),
        new OpenAI.OpenAIClientOptions { Endpoint = new Uri(nvidiaBaseUrl) })
    .GetChatClient(nvidiaModel)
    .AsIChatClient());

builder.Services.AddScoped<IFraudAiAnalyzer, NvidiaFraudAiAnalyzer>();

// WebApi projesindeki controller'ları tanı
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();