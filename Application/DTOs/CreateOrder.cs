using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.DTOs;

public class CreateOrder
{
    public OrderType OrderType { get; set; }
    [Required]
    public required decimal Price { get; set; }
    public string? CustomerName { get; set; }
    public DateTime DeliveryDeadline { get; set; }
}