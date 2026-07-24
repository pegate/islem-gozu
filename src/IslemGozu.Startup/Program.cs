using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Rules;
using IslemGozu.Application.Services;
using IslemGozu.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Infrastructure'i kur (veritabani ve AI istemcisi orada kuruluyor)
IModuleInstaller installer = new ModuleInstaller();
installer.Install(builder.Services, builder.Configuration);

// Fraud kurallari - yeni kural eklerken sadece buraya bir satir eklenecek
builder.Services.AddScoped<IFraudRule, DifferentCountryRule>();
builder.Services.AddScoped<IFraudRule, HighAmountRule>();
builder.Services.AddScoped<IFraudRule, RapidTransactionRule>();

builder.Services.AddScoped<IRuleEngine, RuleEngine>();
builder.Services.AddScoped<IFraudAnalysisService, FraudAnalysisService>();

// WebApi projesindeki controller'lari tani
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

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();