// free signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Contracts.Notifications;

/// <summary>
/// Request sent to Notification service by Alert Engine.
/// </summary>
public record SendNotificationRequest(
  string Channel,
  string RecipientId,
  string Subject,
  string Body
);
