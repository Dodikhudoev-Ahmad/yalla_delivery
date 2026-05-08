using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;


[ApiController]
[Route("api/subscriptions")]
public class SubscriptionController(ISubscriptionService subscriptionService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Subscription>> GetListAsync()
    {
        return await subscriptionService.GetSubscriptionsAsync();
    }

    [HttpPost]
    public async Task<bool> AddSubscriptionAsync(Subscription subscription)
    {
        return await subscriptionService.AddSubscriptionAsync(subscription);
    }

    [HttpPut]
    public async Task<bool> UpdateSubscriptionAsync(Subscription subscription)
    {
        return await subscriptionService.UpdateSubscriptionAsync(subscription);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteSubscriptionAsync(int id)
    {
        return await subscriptionService.DeleteSubscriptionAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<Subscription?> GetSubscriptionByIdAsync(int id)
    {
        return await subscriptionService.GetSubscriptionByIdAsync(id);
    }
}