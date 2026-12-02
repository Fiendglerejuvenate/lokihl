// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Application.Notifications.Dispatcher;

public sealed record AlertItem(
  Guid UserId,
  Guid SubscriptionId,
  string InstrumentTicker,
  string? ExchangeName,
  string IndicatorName,
  string AlertText,
  DateTime TriggeredAt,
  Guid TriggerId,
  byte[]? ImagePng
);
