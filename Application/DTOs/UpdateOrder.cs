using Domain.Enum;

namespace Application.DTOs;

public class UpdateOrder
{
    public decimal? Price { get; set; }
    public string? CustomerName { get; set; }
    public DateTime? DeliveryDeadline { get; set; }
    public bool? IsDiscountApplied { get; set; }
}