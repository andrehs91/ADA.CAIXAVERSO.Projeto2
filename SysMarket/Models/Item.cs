using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SysMarket.Models;

internal class Item
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey("Produto")]
    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    [ForeignKey("Venda")]
    public int VendaId { get; set; }
    public Venda Venda { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(10,3)")]
    public float Quantidade { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Preco { get; set; }
}
