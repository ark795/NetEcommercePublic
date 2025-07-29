namespace NotificationService.API.Contracts;

public record OrderCreated(string OrderId, string UserId, string Status);
