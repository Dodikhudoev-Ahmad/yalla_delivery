using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;

[ApiController]
[Route("api/orders")]

public class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Order>> GetListAsync()
    {
        return await orderService.GetOrdersAsync();
    }

    [HttpPost]
    public async Task<bool> AddOrderAsync(Order order)
    {
        return await orderService.AddOrderAsync(order);
    }

    [HttpPut]
    public async Task<bool> UpdateOrderAsync(Order order)
    {
        return await orderService.UpdateOrderAsync(order);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteOrderAsync(int id)
    {
        return await orderService.DeleteOrderAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await orderService.GetOrderByIdAsync(id);
    }
}
