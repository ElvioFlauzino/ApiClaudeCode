using ApiClaudeCode.Application.Contracts;
using ApiClaudeCode.Application.Interfaces;
using ApiClaudeCode.Entities;

namespace ApiClaudeCode.Application.Services;

public class ProdutoService(IProdutoRepository repository) : IProdutoService
{
    public async Task<List<ProdutoResponse>> GetAllAsync(CancellationToken ct)
    {
        var produtos = await repository.GetAllAsync(ct);
        return produtos.Select(ProdutoResponse.From).ToList();
    }

    public async Task<ProdutoResponse?> GetByIdAsync(int id, CancellationToken ct)
    {
        var produto = await repository.GetByIdAsync(id, ct);
        return produto is null ? null : ProdutoResponse.From(produto);
    }

    public async Task<ProdutoResponse> CreateAsync(ProdutoRequest request, CancellationToken ct)
    {
        var produto = new Produto(request.Name, request.Descricao, request.Preco, request.Estoque);
        await repository.AddAsync(produto, ct);
        return ProdutoResponse.From(produto);
    }

    public async Task<ProdutoResponse?> UpdateAsync(int id, ProdutoRequest request, CancellationToken ct)
    {
        var produto = await repository.GetByIdAsync(id, ct);
        if (produto is null)
            return null;

        produto.Atualizar(request.Name, request.Descricao, request.Preco, request.Estoque);
        await repository.UpdateAsync(produto, ct);
        return ProdutoResponse.From(produto);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct) => repository.DeleteAsync(id, ct);
}
