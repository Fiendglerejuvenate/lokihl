// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Contracts.Events;

public record HealthCheckResponse(
  string ServiceName,
  bool Healthy,
  string? Message
);
