using ApiClaudeCode.Application.Contracts;

namespace ApiClaudeCode.Application.Interfaces;

public interface IProdutoService
{
    Task<List<ProdutoResponse>> GetAllAsync(CancellationToken ct);

    /// <returns><c>null</c> quando o produto não existe.</returns>
    Task<ProdutoResponse?> GetByIdAsync(int id, CancellationToken ct);

    Task<ProdutoResponse> CreateAsync(ProdutoRequest request, CancellationToken ct);

    /// <returns><c>null</c> quando o produto não existe.</returns>
    Task<ProdutoResponse?> UpdateAsync(int id, ProdutoRequest request, CancellationToken ct);

    /// <returns><c>false</c> quando o produto não existe.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
