using Application.interfaces;
using Hangfire;
using Hangfire.PostgreSql;
using Infrastructure.BackgroundTask;
using Infrastructure.Data;
using Infrastructure.Redis;
using Infrastructure.Repository;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var db = builder.Configuration.GetConnectionString("DefaultConnectionString");
var redis = builder.Configuration.GetConnectionString("RedisConnection");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationContext>(op 
    => op.UseNpgsql(db));

builder.Services.AddHostedService<CheckingOrders>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IRedisCache, RedisCache>();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"];
});
builder.Services.AddHangfire(config =>
    config.UsePostgreSqlStorage(builder.Configuration.GetConnectionString("DefaultConnectionString")));

builder.Services.AddHangfireServer();


var app = builder.Build();

using var scope = app.Services.CreateScope();
var serviceProvider = scope.ServiceProvider;
var datacontext = serviceProvider.GetRequiredService<ApplicationContext>();
await datacontext.Database.MigrateAsync();

//hangfire
var recurringJobManager = serviceProvider.GetRequiredService<IRecurringJobManager>();

recurringJobManager.AddOrUpdate<DeleteOrder>(
    "delete-categories",
    service => service.DeleteOrders(),
    "0 0 1 * *");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHangfireDashboard();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
