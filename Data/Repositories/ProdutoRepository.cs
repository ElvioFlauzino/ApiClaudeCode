using ApiClaudeCode.Application.Interfaces;
using ApiClaudeCode.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiClaudeCode.Data.Repositories;

public class ProdutoRepository(AppDbContext db) : IProdutoRepository
{
    public Task<List<Produto>> GetAllAsync(CancellationToken ct) =>
        db.Produtos.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);

    public Task<Produto?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddAsync(Produto produto, CancellationToken ct)
    {
        db.Produtos.Add(produto);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Produto produto, CancellationToken ct)
    {
        db.Produtos.Update(produto);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct) =>
        await db.Produtos.Where(p => p.Id == id).ExecuteDeleteAsync(ct) > 0;
}
