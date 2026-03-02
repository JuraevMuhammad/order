using Application.DTOs;
using Domain.Entity;
using Domain.Response;

namespace Application.interfaces;

public interface IOrderService
{
    Task<Response<string>> CreateOrder(CreateOrder order);
    Task<Response<List<GetOrder>>> GetAllOrders();
    Task<Response<GetOrder>> GetOrder(int id);
    Task<Response<string>> UpdateOrder(int id, UpdateOrder order);
    Task<Response<string>> DeleteOrder(int id);
}