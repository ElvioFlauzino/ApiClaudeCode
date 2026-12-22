using ApiClaudeCode.Entities;
using Microsoft.AspNetCore.Diagnostics;

namespace ApiClaudeCode.Endpoints;

/// <summary>Converte violações de regra de negócio em respostas 400.</summary>
public class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not DomainException)
            return false;

        context.Response.StatusCode = StatusCodes.Status400BadRequest;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails =
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Dados inválidos",
                Detail = exception.Message
            }
        });
    }
}
