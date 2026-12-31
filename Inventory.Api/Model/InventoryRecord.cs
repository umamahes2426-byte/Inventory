
using System.ComponentModel.DataAnnotations;

namespace Inventory.Api.Models;

public class InventoryRecord
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int QuantityChange { get; set; }

    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; }

    public Product? Product { get; set; }
}
