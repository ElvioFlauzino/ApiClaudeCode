using ApiClaudeCode.Application.Interfaces;
using ApiClaudeCode.Application.Services;

namespace ApiClaudeCode.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddScoped<IProdutoService, ProdutoService>();
}
