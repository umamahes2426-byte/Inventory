
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Api.Models;

public class Sale
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "numeric(18,2)")]
    public decimal UnitPrice { get; set; }

    public DateTime SaleDate { get; set; }

    [MaxLength(100)]
    public string Customer { get; set; } = string.Empty;

    public Product? Product { get; set; }
}
