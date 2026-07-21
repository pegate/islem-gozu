using Microsoft.Extensions.DependencyInjection;

namespace IslemGozu.Application.Interfaces;

public interface IModuleInstaller
{
    void Install(IServiceCollection services, string connectionString);
}