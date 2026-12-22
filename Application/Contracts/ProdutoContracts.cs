using ApiClaudeCode.Entities;

namespace ApiClaudeCode.Application.Contracts;

public record ProdutoRequest(string Name, string? Descricao, decimal Preco, int Estoque);

public record ProdutoResponse(int Id, string Name, string Descricao, decimal Preco, int Estoque)
{
    public static ProdutoResponse From(Produto p) =>
        new(p.Id, p.Name, p.Descricao, p.Preco, p.Estoque);
}
