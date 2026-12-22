namespace ApiClaudeCode.Entities;

public class Produto
{
    public const int NameMaxLength = 100;
    public const int DescricaoMaxLength = 500;

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public decimal Preco { get; private set; }
    public int Estoque { get; private set; }

    // Usado pelo EF Core ao materializar a entidade.
    private Produto() { }

    public Produto(string name, string? descricao, decimal preco, int estoque)
    {
        Atualizar(name, descricao, preco, estoque);
    }

    public void Atualizar(string name, string? descricao, decimal preco, int estoque)
    {
        name = name?.Trim() ?? string.Empty;
        descricao = descricao?.Trim() ?? string.Empty;

        if (name.Length == 0)
            throw new DomainException("O nome do produto é obrigatório.");

        if (name.Length > NameMaxLength)
            throw new DomainException($"O nome do produto deve ter no máximo {NameMaxLength} caracteres.");

        if (descricao.Length > DescricaoMaxLength)
            throw new DomainException($"A descrição deve ter no máximo {DescricaoMaxLength} caracteres.");

        if (preco <= 0)
            throw new DomainException("O preço deve ser maior que zero.");

        if (estoque < 0)
            throw new DomainException("O estoque não pode ser negativo.");

        Name = name;
        Descricao = descricao;
        Preco = preco;
        Estoque = estoque;
    }
}
