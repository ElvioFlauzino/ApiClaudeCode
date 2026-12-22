using ApiClaudeCode.Application.Contracts;
using ApiClaudeCode.Application.Services;
using ApiClaudeCode.Entities;

namespace ApiClaudeCode.Tests.Application;

public class ProdutoServiceTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;
    private static readonly ProdutoRequest Mouse = new("Mouse", "Sem fio", 89.90m, 25);
    private static readonly ProdutoRequest Teclado = new("Teclado", "Mecânico", 249.90m, 15);
    private static readonly ProdutoRequest Invalido = new("Mouse", null, 0m, 1);

    private readonly ProdutoService _service = new(new FakeProdutoRepository());

    [Fact]
    public async Task GetAll_SemProdutos_RetornaListaVazia()
    {
        Assert.Empty(await _service.GetAllAsync(Ct));
    }

    [Fact]
    public async Task GetAll_RetornaTodosOsProdutos()
    {
        var mouse = await _service.CreateAsync(Mouse, Ct);
        var teclado = await _service.CreateAsync(Teclado, Ct);

        Assert.Equal([mouse, teclado], await _service.GetAllAsync(Ct));
    }

    [Fact]
    public async Task GetById_Existente_RetornaOProduto()
    {
        await _service.CreateAsync(Mouse, Ct);
        var teclado = await _service.CreateAsync(Teclado, Ct);

        Assert.Equal(teclado, await _service.GetByIdAsync(teclado.Id, Ct));
    }

    [Fact]
    public async Task GetById_Inexistente_RetornaNull()
    {
        Assert.Null(await _service.GetByIdAsync(99, Ct));
    }

    [Fact]
    public async Task Create_Valido_PersisteERetornaComId()
    {
        var criado = await _service.CreateAsync(Mouse, Ct);

        Assert.Equal(new ProdutoResponse(1, "Mouse", "Sem fio", 89.90m, 25), criado);
        Assert.Equal(criado, await _service.GetByIdAsync(1, Ct));
    }

    [Fact]
    public async Task Create_Invalido_LancaDomainExceptionENaoPersiste()
    {
        await Assert.ThrowsAsync<DomainException>(() => _service.CreateAsync(Invalido, Ct));

        Assert.Empty(await _service.GetAllAsync(Ct));
    }

    [Fact]
    public async Task Update_Existente_PersisteERetornaAtualizado()
    {
        var criado = await _service.CreateAsync(Mouse, Ct);

        var atualizado = await _service.UpdateAsync(criado.Id, Teclado, Ct);

        Assert.Equal(new ProdutoResponse(criado.Id, "Teclado", "Mecânico", 249.90m, 15), atualizado);
        Assert.Equal(atualizado, await _service.GetByIdAsync(criado.Id, Ct));
    }

    [Fact]
    public async Task Update_Inexistente_RetornaNullENaoCria()
    {
        Assert.Null(await _service.UpdateAsync(99, Mouse, Ct));
        Assert.Empty(await _service.GetAllAsync(Ct));
    }

    [Fact]
    public async Task Update_Invalido_LancaDomainExceptionEMantemOOriginal()
    {
        var criado = await _service.CreateAsync(Mouse, Ct);

        await Assert.ThrowsAsync<DomainException>(() => _service.UpdateAsync(criado.Id, Invalido, Ct));

        Assert.Equal(criado, await _service.GetByIdAsync(criado.Id, Ct));
    }

    [Fact]
    public async Task Delete_Existente_RemoveApenasOProdutoInformado()
    {
        var mouse = await _service.CreateAsync(Mouse, Ct);
        var teclado = await _service.CreateAsync(Teclado, Ct);

        Assert.True(await _service.DeleteAsync(mouse.Id, Ct));
        Assert.Equal([teclado], await _service.GetAllAsync(Ct));
    }

    [Fact]
    public async Task Delete_Inexistente_RetornaFalse()
    {
        Assert.False(await _service.DeleteAsync(99, Ct));
    }
}
