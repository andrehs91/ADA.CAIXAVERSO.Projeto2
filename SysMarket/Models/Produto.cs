using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SysMarket.Enums;

namespace SysMarket.Models;

internal class Produto(
    string nome,
    Medidas medida,
    decimal preco)
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = nome;

    [Required]
    public Medidas Medida { get; set; } = medida;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Preco { get; set; } = preco;

    [Required]
    [Column(TypeName = "decimal(10,3)")]
    public float QuantidadeEmEstoque { get; set; } = 0;

    [Required]
    [Column(TypeName = "decimal(5,4)")]
    public float PercentualDesconto { get; set; } = 0;

    public ICollection<Item> Itens { get; set; } = [];

    public void InformarQuantidadeEmEstoque(float quantidade)
    {
        ValidarQuantidade(quantidade);
        QuantidadeEmEstoque = quantidade;
    }

    public void InformarPercentualDesconto(float percentualDesconto)
    {
        ValidarPercentualDesconto(percentualDesconto);
        PercentualDesconto = percentualDesconto;
    }

    public decimal CalcularPreco()
    {
        return Preco * (decimal)(1 - PercentualDesconto);
    }

    public decimal CalcularPrecoFinal(float quantidade)
    {
        ValidarQuantidade(quantidade);
        ValidarQuantidadeEmEstoque(quantidade);

        return Preco * (decimal)quantidade * (decimal)(1 - PercentualDesconto);
    }

    public void DeduzirEstoque(float quantidade)
    {
        ValidarQuantidade(quantidade);
        ValidarQuantidadeEmEstoque(quantidade);

        if (quantidade <= 0)
        {
            Console.WriteLine("  ATENÇÃO! A quantidade a deduzir não pode ser menor ou igual a zero.");
            throw new InvalidOperationException("Quantidade inválida.");
        }

        QuantidadeEmEstoque -= quantidade;
    }

    public string ObterDescricaoMedida()
    {
        if (Medida == Medidas.Unidade)
        {
            return "unidade";
        }
        else
        {
            return "kilograma";
        }
    }

    private void ValidarQuantidade(float quantidade)
    {
        if (Medida == Medidas.Unidade && quantidade != (int)quantidade)
        {
            Console.WriteLine("  ATENÇÃO! Para produtos vendidos por unidade, a quantidade deve ser um valor inteiro.");
            throw new InvalidOperationException("Quantidade inválida.");
        }
    }

    private void ValidarQuantidadeEmEstoque(float quantidade)
    {
        if (quantidade > QuantidadeEmEstoque)
        {
            Console.WriteLine("  ATENÇÃO! A quantidade desejada é maior do que a disponível em estoque.");
            throw new InvalidOperationException("Quantidade inválida.");
        }
    }

    private void ValidarPercentualDesconto(float percentualDesconto)
    {
        if (percentualDesconto < 0 || percentualDesconto >= 1)
        {
            Console.WriteLine("  ATENÇÃO! O percentual de desconto deve ser um valor maior ou igual a zero e menor que um.");
            throw new InvalidOperationException("Percentual de desconto inválido.");
        }
    }
}
