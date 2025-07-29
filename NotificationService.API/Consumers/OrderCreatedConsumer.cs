using MassTransit;
using Microsoft.AspNetCore.SignalR;
using NotificationService.API.Contracts;
using NotificationService.API.Hubs;

namespace NotificationService.API.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    private readonly IHubContext<NotificationHub> _hub;

    public OrderCreatedConsumer(IHubContext<NotificationHub> hub)
    {
        _hub = hub;
    }

    public async Task Consume(ConsumeContext<OrderCreated> context)
    {
        await _hub.Clients.All.SendAsync("OrderCreated", context.Message);
    }
}
