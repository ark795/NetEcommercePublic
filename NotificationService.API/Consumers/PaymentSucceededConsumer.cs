using MassTransit;
using Microsoft.AspNetCore.SignalR;
using NotificationService.API.Contracts;
using NotificationService.API.Hubs;

namespace NotificationService.API.Consumers;

public class PaymentSucceededConsumer : IConsumer<PaymentSucceeded>
{
    private readonly IHubContext<NotificationHub> _hub;

    public PaymentSucceededConsumer(IHubContext<NotificationHub> hub)
    {
        _hub = hub;
    }

    public async Task Consume(ConsumeContext<PaymentSucceeded> context)
    {
        await _hub.Clients.All.SendAsync("PaymentSucceeded", context.Message);
    }
}
