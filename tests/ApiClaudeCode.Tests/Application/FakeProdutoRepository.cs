using ApiClaudeCode.Application.Interfaces;
using ApiClaudeCode.Entities;

namespace ApiClaudeCode.Tests.Application;

/// <summary>
/// Repositório em memória. Como o real, devolve cópias: uma alteração só é persistida via <see cref="UpdateAsync"/>.
/// </summary>
public class FakeProdutoRepository : IProdutoRepository
{
    private readonly SortedDictionary<int, Produto> _produtos = [];
    private int _ultimoId;

    public Task<List<Produto>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult(_produtos.Values.Select(Copiar).ToList());

    public Task<Produto?> GetByIdAsync(int id, CancellationToken ct) =>
        Task.FromResult(_produtos.TryGetValue(id, out var produto) ? Copiar(produto) : null);

    public Task AddAsync(Produto produto, CancellationToken ct)
    {
        DefinirId(produto, ++_ultimoId);
        _produtos.Add(produto.Id, Copiar(produto));
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Produto produto, CancellationToken ct)
    {
        _produtos[produto.Id] = Copiar(produto);
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct) => Task.FromResult(_produtos.Remove(id));

    private static Produto Copiar(Produto p)
    {
        var copia = new Produto(p.Name, p.Descricao, p.Preco, p.Estoque);
        DefinirId(copia, p.Id);
        return copia;
    }

    // O setter de Id é privado; na aplicação, quem o preenche é o EF Core.
    private static void DefinirId(Produto produto, int id) =>
        typeof(Produto).GetProperty(nameof(Produto.Id))!.SetValue(produto, id);
}
