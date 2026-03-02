using Domain.Enum;

namespace Application.DTOs;

public class GetOrder
{
    public int Id { get; set; }
    public OrderType OrderType { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public string? CustomerName { get; set; }
    public DateTime DeliveryDeadline { get; set; }
    public bool IsDiscountApplied { get; set; } = false;
}