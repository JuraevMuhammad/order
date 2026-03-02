using Domain.Entity;
using Infrastructure.Data;
using Infrastructure.Redis;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationContext _context;
    private readonly IRedisCache _cache;

    public OrderRepository(ApplicationContext context, IRedisCache cache)
    {
        _context = context;
        _cache = cache;
    }
    
    public async Task<int> CreateOrder(Order order)
    {
        const string key = "orders:all";
        await _context.Orders.AddAsync(order);
        var result = await _context.SaveChangesAsync();
        if (result > 0)
            await _cache.RemoveDataAsync(key);
        return result;
    }

    public async Task<Order?> GetOrder(int id)
    {
        var key = $"order:{id}";
        var cacheOrder = await _cache.GetDataAsync<Order>(key);
        if(cacheOrder != null)
        {
            Console.WriteLine("==================GET IN CACHE===================");
            return cacheOrder;
        }
        var order = await _context.Orders.FindAsync(id);
        Console.WriteLine("==================GET IN DATABASE===================");
        
        await _cache.SetDataAsync(key, order);
        return order;
    }

    public async Task<List<Order>?> GetOrders()
    {
        const string key = "orders:all";
        var orders = await _cache.GetDataAsync<List<Order>>(key);
        if (orders != null)
        {
            Console.WriteLine("==================GET IN CACHE===================");
            return orders;
        }

        var ordersDb = await _context.Orders.ToListAsync();
        Console.WriteLine("==================GET IN DATABASE===================");
        
        await _cache.SetDataAsync(key, ordersDb);
        return ordersDb;
    }

    public async Task<int> SaveChangeAsync(Order? order)
    {
        const string key = "order:all";
        if(order != null)
            await _context.Orders.AddAsync(order);
        var result = await _context.SaveChangesAsync();
        if (result > 0)
        {
            await _cache.RemoveDataAsync(key);
        }
        return result;
    }

    public async Task<int> DeleteOrder(int id)
    {
        const string key = "order:all";
        var res = await _context.Orders.FindAsync(id);
        if (res == null)
            return 0;
        _context.Orders.Remove(res);
        var result = await _context.SaveChangesAsync();
        if (result > 0)
        {
            await _cache.RemoveDataAsync(key);
        }
        return result;
    }
}