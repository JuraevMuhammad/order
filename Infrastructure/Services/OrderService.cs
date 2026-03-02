using System.Net;
using Application.DTOs;
using Application.interfaces;
using Domain.Entity;
using Domain.Enum;
using Domain.Response;
using Infrastructure.Redis;
using Infrastructure.Repository;

namespace Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IRedisCache _cache;

    public OrderService(IOrderRepository repository, IRedisCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    #region CreateOrder

    public async Task<Response<string>> CreateOrder(CreateOrder order)
    {
        var created = new Order()
        {
            OrderType = order.OrderType,
            Price = order.Price,
            CustomerName = order.CustomerName,
            DeliveryDeadline = order.DeliveryDeadline,
        };
        await _repository.CreateOrder(created);
        return new Response<string>(HttpStatusCode.Created, "Order created");
    }

    #endregion

    #region GetAllOrders

    public async Task<Response<List<GetOrder>>> GetAllOrders()
    {
        var orders = await _repository.GetOrders();
        if(orders == null)
            return new Response<List<GetOrder>>(HttpStatusCode.NotFound, "Orders not found");
        var getOrders = orders.Select(x => new GetOrder()
        {
            Id = x.Id,
            OrderType = x.OrderType,
            Price = x.Price,
            CustomerName = x.CustomerName,
            DeliveryDeadline = x.DeliveryDeadline,
            CreatedAt = x.CreatedAt,
            IsDiscountApplied = x.IsDiscountApplied,
        }).ToList();
        return new Response<List<GetOrder>>(getOrders);
    }

    #endregion

    #region GetOrder

    public async Task<Response<GetOrder>> GetOrder(int id)
    {
        var order = await _repository.GetOrder(id);
        if (order == null)
            return new Response<GetOrder>(HttpStatusCode.NotFound, "Order not found");
        var getOrder = new GetOrder()
        {
            Id = order.Id,
            OrderType = order.OrderType,
            Price = order.Price,
            CustomerName = order.CustomerName,
            DeliveryDeadline = order.DeliveryDeadline,
            CreatedAt = order.CreatedAt,
            IsDiscountApplied = order.IsDiscountApplied,
        };
        return new Response<GetOrder>(getOrder);
    }

    #endregion

    #region UpdateOrder

    public async Task<Response<string>> UpdateOrder(int id, UpdateOrder order)
    {
        var returnOrder = await _repository.GetOrder(id);
        if(returnOrder == null)
            return new Response<string>(HttpStatusCode.NotFound, "Order not found");
        
        var diff = DateTime.UtcNow - returnOrder.CreatedAt;
        var totalDays = diff.TotalDays;
        
        switch (returnOrder.OrderType)
        {
            case OrderType.Express:
            {
                var res = DateTime.UtcNow.Hour - returnOrder.CreatedAt.Hour;
                if (res >= 2)
                {
                    returnOrder.Price -= (returnOrder.Price * 20 / 100);
                    returnOrder.IsDiscountApplied = true;
                }
                break;
            }
            case OrderType.Standard:
            {
                if (totalDays > 1)
                {
                    returnOrder.Price -= (returnOrder.Price * 20 / 100);
                    returnOrder.IsDiscountApplied = true;
                }
                break;
            }
            case OrderType.Economy:
            {
                if (totalDays > 3)
                {
                    returnOrder.Price -= (returnOrder.Price * 20 / 100);
                    returnOrder.IsDiscountApplied = true;
                }
                break;
            }
        }

        var result = await _repository.SaveChangeAsync(null);
        return result > 0
            ? new Response<string>(HttpStatusCode.OK, "Order Updated")
            : new Response<string>(HttpStatusCode.BadRequest, "Order not updated");
    }

    #endregion

    #region DeleteOrder

    public async Task<Response<string>> DeleteOrder(int id)
    {
        var res = await _repository.GetOrder(id);
        if(res == null)
            return new Response<string>(HttpStatusCode.NotFound, "Order not found");
        res.IsDeleted = true;
        await _cache.RemoveDataAsync($"order:{id}");
        return new Response<string>(HttpStatusCode.OK, "Order deleted");
    }

    #endregion
}