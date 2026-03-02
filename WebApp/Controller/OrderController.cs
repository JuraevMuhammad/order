using Application.DTOs;
using Application.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controller;

[ApiController]
[Route("[controller]")]
public class OrderController(IOrderService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrder order)
    {
        var result = await service.CreateOrder(order);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var res = await service.GetAllOrders();
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("id")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var res = await service.GetOrder(id);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateOrder(int id, UpdateOrder order)
    {
        var res = await service.UpdateOrder(id, order);
        return StatusCode(res.StatusCode, res);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var res = await service.DeleteOrder(id);
        return StatusCode(res.StatusCode, res);
    }
}