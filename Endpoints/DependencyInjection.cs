namespace ApiClaudeCode.Endpoints;

public static class DependencyInjection
{
    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<DomainExceptionHandler>();

        // Traduz os títulos de erro padrão do ASP.NET Core, preservando os definidos pela aplicação.
        return services.AddProblemDetails(options =>
            options.CustomizeProblemDetails = context =>
            {
                var problem = context.ProblemDetails;
                problem.Title = problem.Status switch
                {
                    400 when problem.Title is null or "Bad Request" or "One or more validation errors occurred." => "Requisição inválida",
                    404 => "Recurso não encontrado",
                    405 => "Método não permitido",
                    415 => "Tipo de mídia não suportado",
                    500 => "Ocorreu um erro ao processar a requisição",
                    _ => problem.Title
                };
            });
    }
}
