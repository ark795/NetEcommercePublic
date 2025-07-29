namespace NotificationService.API.Contracts;

public record PaymentSucceeded(string OrderId, string UserId, string PaymentId);
