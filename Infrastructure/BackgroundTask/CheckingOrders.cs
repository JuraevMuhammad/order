using Domain.Enum;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.BackgroundTask;

public class CheckingOrders(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine("Checking orders...");
            var scope = serviceScopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
            var now = DateTime.UtcNow;
            
            var result = await dbContext.Orders.Where(x => !x.IsDiscountApplied).ToListAsync(stoppingToken);
            foreach (var order in result)
            {
                switch (order.OrderType)
                {
                    case OrderType.Express:
                        var res = DateTime.UtcNow - order.CreatedAt;
                        if (res.TotalHours >= 2)
                        {
                            order.Price -= (order.Price * 20 / 100);
                            order.IsDiscountApplied = true;
                            Console.WriteLine("+1 sale");
                        }

                        break;
                    case OrderType.Standard:
                    {
                        var diff = DateTime.UtcNow - order.CreatedAt;
                        var totalDays = diff.TotalDays;
                        if (totalDays > 1)
                        {
                            order.Price -= (order.Price * 20 / 100);
                            order.IsDiscountApplied = true;
                            Console.WriteLine("+1 sale");
                        }

                        break;
                    }
                    case OrderType.Economy:
                    {
                        var diff = DateTime.UtcNow - order.CreatedAt;
                        var totalDays = diff.TotalDays;
                        if (totalDays > 3)
                        {
                            order.Price -= (order.Price * 20 / 100);
                            order.IsDiscountApplied = true;
                            Console.WriteLine("+1 sale");
                        }

                        break;
                    }
                }
                Console.WriteLine("Being checked...");
            }
            
            var save = await dbContext.SaveChangesAsync(stoppingToken);
            Console.WriteLine("Updated Orders");
            
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}