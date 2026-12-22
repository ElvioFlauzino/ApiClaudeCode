using ApiClaudeCode.Application.Interfaces;
using ApiClaudeCode.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ApiClaudeCode.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddData(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        return services.AddScoped<IProdutoRepository, ProdutoRepository>();
    }

    /// <summary>Cria o banco SQLite e o schema na primeira execução (sem migrations).</summary>
    public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
    }
}
