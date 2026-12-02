// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Domain.Models.Notifications;

namespace StockIndicators.Application.Subscriptions.CreateSubscription;

public record SubscriptionOutputRequest(
  NotificationChannel Channel,
  Guid? NotificationTemplateId,
  Guid? PushSubscriptionId,
  long? ChatId,
  string? Target
);
