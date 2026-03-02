using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.BackgroundTask;

public class DeleteOrder(IServiceScopeFactory serviceScopeFactory)
{
    public async Task DeleteOrders()
    {
        Console.WriteLine("Deleting Orders");
        using var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var orders = await context.Orders.Where(x => (DateTime.UtcNow - x.CreatedAt).TotalDays >= 3).ToListAsync();
        if (orders.Count == 0) return;
        context.Orders.RemoveRange(orders);
        await context.SaveChangesAsync();
        await Task.Delay(TimeSpan.FromSeconds(30));
        Console.WriteLine("Orders Deleted");
    }
}