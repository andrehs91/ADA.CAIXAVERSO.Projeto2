using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SysMarket.Models;

internal class Venda
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateTime DataHora { get; set; } = DateTime.Now;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorTotal { get; set; }

    public ICollection<Item> Itens { get; set; } = [];

    public void DefinirValorTotal()
    {
        foreach (var item in Itens)
        {
            ValorTotal += (decimal)item.Quantidade * item.Preco;
        }
    }
}
