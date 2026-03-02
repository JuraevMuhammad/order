using Application.DTOs;
using Domain.Entity;

namespace Infrastructure.Repository;

public interface IOrderRepository
{
    Task<int> CreateOrder(Order order);
    Task<Order?> GetOrder(int id);
    Task<List<Order>?> GetOrders();
    Task<int> SaveChangeAsync(Order? order);
    Task<int> DeleteOrder(int id);
}