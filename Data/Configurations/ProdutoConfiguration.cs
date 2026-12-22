using ApiClaudeCode.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiClaudeCode.Data.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(Produto.NameMaxLength);

        builder.Property(p => p.Descricao)
            .IsRequired()
            .HasMaxLength(Produto.DescricaoMaxLength);

        builder.Property(p => p.Preco)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.Estoque)
            .IsRequired();

        builder.HasIndex(p => p.Name);

        // Objetos anônimos porque os setters da entidade são privados.
        builder.HasData(
            new { Id = 1, Name = "Mouse sem fio", Descricao = "Mouse óptico 1600 DPI", Preco = 89.90m, Estoque = 25 },
            new { Id = 2, Name = "Teclado mecânico", Descricao = "Teclado mecânico padrão ABNT2", Preco = 249.90m, Estoque = 15 },
            new { Id = 3, Name = "Monitor 24 polegadas", Descricao = "Monitor Full HD com entrada HDMI", Preco = 799.90m, Estoque = 10 });
    }
}
