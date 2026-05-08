using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;


[ApiController]
[Route("api/orderitems")]
public class OrderItemController(IOrderItemService orderItemService) : ControllerBase
{
    [HttpGet]
    public async Task<List<OrderItem>> GetListAsync()
    {
        return await orderItemService.GetOrderItemsAsync();
    }

    [HttpPost]
    public async Task<bool> AddOrderItemAsync(OrderItem orderItem)
    {
        return await orderItemService.AddOrderItemAsync(orderItem);
    }

    [HttpPut]
    public async Task<bool> UpdateOrderItemAsync(OrderItem orderItem)
    {
        return await orderItemService.UpdateOrderItemAsync(orderItem);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteOrderItemAsync(int id)
    {
        return await orderItemService.DeleteOrderItemAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<OrderItem?> GetOrderItemByIdAsync(int id)
    {
        return await orderItemService.GetOrderItemByIdAsync(id);
    }
}