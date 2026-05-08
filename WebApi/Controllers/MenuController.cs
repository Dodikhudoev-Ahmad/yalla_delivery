using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;


[ApiController]
[Route("api/menus")]
public class MenuController(IMenuService menuService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Menu>> GetListAsync()
    {
        return await menuService.GetMenusAsync();
    }

    [HttpPost]
    public async Task<bool> AddMenuAsync(Menu menu)
    {
        return await menuService.AddMenuAsync(menu);
    }

    [HttpPut]
    public async Task<bool> UpdateMenuAsync(Menu menu)
    {
        return await menuService.UpdateMenuAsync(menu);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteMenuAsync(int id)
    {
        return await menuService.DeleteMenuAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<Menu?> GetMenuByIdAsync(int id)
    {
        return await menuService.GetMenuByIdAsync(id);
    }
}