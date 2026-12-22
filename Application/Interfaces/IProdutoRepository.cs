using ApiClaudeCode.Entities;

namespace ApiClaudeCode.Application.Interfaces;

public interface IProdutoRepository
{
    Task<List<Produto>> GetAllAsync(CancellationToken ct);
    Task<Produto?> GetByIdAsync(int id, CancellationToken ct);
    Task AddAsync(Produto produto, CancellationToken ct);
    Task UpdateAsync(Produto produto, CancellationToken ct);

    /// <returns><c>false</c> quando o produto não existe.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
