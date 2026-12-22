using ApiClaudeCode.Application.Contracts;
using ApiClaudeCode.Application.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ApiClaudeCode.Endpoints;

public static class ProdutoEndpoints
{
    public static RouteGroupBuilder MapProdutoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/produtos").WithTags("Produtos");

        group.MapGet("/", GetAll);
        group.MapGet("/{id:int}", GetById).WithName("GetProdutoById");
        group.MapPost("/", Create);
        group.MapPut("/{id:int}", Update);
        group.MapDelete("/{id:int}", Delete);

        return group;
    }

    private static async Task<Ok<List<ProdutoResponse>>> GetAll(IProdutoService service, CancellationToken ct) =>
        TypedResults.Ok(await service.GetAllAsync(ct));

    private static async Task<Results<Ok<ProdutoResponse>, NotFound>> GetById(
        int id, IProdutoService service, CancellationToken ct)
    {
        var produto = await service.GetByIdAsync(id, ct);
        return produto is null ? TypedResults.NotFound() : TypedResults.Ok(produto);
    }

    private static async Task<CreatedAtRoute<ProdutoResponse>> Create(
        ProdutoRequest request, IProdutoService service, CancellationToken ct)
    {
        var produto = await service.CreateAsync(request, ct);
        return TypedResults.CreatedAtRoute(produto, "GetProdutoById", new { id = produto.Id });
    }

    private static async Task<Results<Ok<ProdutoResponse>, NotFound>> Update(
        int id, ProdutoRequest request, IProdutoService service, CancellationToken ct)
    {
        var produto = await service.UpdateAsync(id, request, ct);
        return produto is null ? TypedResults.NotFound() : TypedResults.Ok(produto);
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        int id, IProdutoService service, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? TypedResults.NoContent() : TypedResults.NotFound();
}
