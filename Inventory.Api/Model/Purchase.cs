
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Api.Models;

public class Purchase
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "numeric(18,2)")]
    public decimal UnitCost { get; set; }

    public DateTime PurchaseDate { get; set; }

    [MaxLength(100)]
    public string Supplier { get; set; } = string.Empty;

    public Product? Product { get; set; }
}
