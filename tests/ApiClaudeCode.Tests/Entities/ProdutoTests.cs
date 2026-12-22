using ApiClaudeCode.Entities;

namespace ApiClaudeCode.Tests.Entities;

public class ProdutoTests
{
    [Fact]
    public void Construtor_ComDadosValidos_PreencheAsPropriedades()
    {
        var produto = new Produto("Mouse", "Sem fio", 89.90m, 25);

        Assert.Equal("Mouse", produto.Name);
        Assert.Equal("Sem fio", produto.Descricao);
        Assert.Equal(89.90m, produto.Preco);
        Assert.Equal(25, produto.Estoque);
    }

    [Fact]
    public void Construtor_RemoveEspacosDasExtremidades()
    {
        var produto = new Produto("  Mouse  ", "  Sem fio  ", 10m, 1);

        Assert.Equal("Mouse", produto.Name);
        Assert.Equal("Sem fio", produto.Descricao);
    }

    [Fact]
    public void Construtor_ComDescricaoNula_UsaTextoVazio()
    {
        var produto = new Produto("Mouse", null, 10m, 1);

        Assert.Equal(string.Empty, produto.Descricao);
    }

    [Fact]
    public void Construtor_AceitaValoresNoLimite()
    {
        var name = new string('n', Produto.NameMaxLength);
        var descricao = new string('d', Produto.DescricaoMaxLength);

        var produto = new Produto(name, descricao, 0.01m, 0);

        Assert.Equal(name, produto.Name);
        Assert.Equal(descricao, produto.Descricao);
        Assert.Equal(0.01m, produto.Preco);
        Assert.Equal(0, produto.Estoque);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_SemNome_LancaDomainException(string? name)
    {
        var ex = Assert.Throws<DomainException>(() => new Produto(name!, null, 10m, 1));

        Assert.Equal("O nome do produto é obrigatório.", ex.Message);
    }

    [Fact]
    public void Construtor_ComNomeLongoDemais_LancaDomainException()
    {
        var name = new string('n', Produto.NameMaxLength + 1);

        var ex = Assert.Throws<DomainException>(() => new Produto(name, null, 10m, 1));

        Assert.Equal("O nome do produto deve ter no máximo 100 caracteres.", ex.Message);
    }

    [Fact]
    public void Construtor_ComDescricaoLongaDemais_LancaDomainException()
    {
        var descricao = new string('d', Produto.DescricaoMaxLength + 1);

        var ex = Assert.Throws<DomainException>(() => new Produto("Mouse", descricao, 10m, 1));

        Assert.Equal("A descrição deve ter no máximo 500 caracteres.", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Construtor_ComPrecoNaoPositivo_LancaDomainException(int preco)
    {
        var ex = Assert.Throws<DomainException>(() => new Produto("Mouse", null, preco, 1));

        Assert.Equal("O preço deve ser maior que zero.", ex.Message);
    }

    [Fact]
    public void Construtor_ComEstoqueNegativo_LancaDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new Produto("Mouse", null, 10m, -1));

        Assert.Equal("O estoque não pode ser negativo.", ex.Message);
    }

    [Fact]
    public void Atualizar_ComDadosValidos_AlteraAsPropriedades()
    {
        var produto = new Produto("Mouse", "Sem fio", 10m, 1);

        produto.Atualizar("Teclado", "Mecânico", 20m, 2);

        Assert.Equal("Teclado", produto.Name);
        Assert.Equal("Mecânico", produto.Descricao);
        Assert.Equal(20m, produto.Preco);
        Assert.Equal(2, produto.Estoque);
    }

    [Fact]
    public void Atualizar_ComDadoInvalido_NaoAlteraNada()
    {
        var produto = new Produto("Mouse", "Sem fio", 10m, 1);

        Assert.Throws<DomainException>(() => produto.Atualizar("Teclado", "Mecânico", 20m, -1));

        Assert.Equal("Mouse", produto.Name);
        Assert.Equal("Sem fio", produto.Descricao);
        Assert.Equal(10m, produto.Preco);
        Assert.Equal(1, produto.Estoque);
    }
}
