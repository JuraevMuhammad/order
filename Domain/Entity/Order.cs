using System.ComponentModel.DataAnnotations;
using System.Data;
using Domain.Enum;

namespace Domain.Entity;

public class Order
{
    public int Id { get; set; }
    public OrderType OrderType { get; set; }
    [Required]
    public required decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
    
    public string? CustomerName { get; set; }
    public DateTime DeliveryDeadline { get; set; }
    public bool IsDiscountApplied { get; set; } = false;
}