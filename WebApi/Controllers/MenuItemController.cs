using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;


[ApiController]
[Route("api/menuitems")]
public class MenuItemController(IMenuItemService menuItemService) : ControllerBase
{
    [HttpGet]
    public async Task<List<MenuItem>> GetListAsync()
    {
        return await menuItemService.GetMenuItemsAsync();
    }

    [HttpPost]
    public async Task<bool> AddMenuItemAsync(MenuItem menuItem)
    {
        return await menuItemService.AddMenuItemAsync(menuItem);
    }

    [HttpPut]
    public async Task<bool> UpdateMenuItemAsync(MenuItem menuItem)
    {
        return await menuItemService.UpdateMenuItemAsync(menuItem);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteMenuItemAsync(int id)
    {
        return await menuItemService.DeleteMenuItemAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        return await menuItemService.GetMenuItemByIdAsync(id);
    }
}