// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Domain.Models.Indicators;

/// <summary>Which 52-week extreme the condition watches: both sides, the high, or the low.</summary>
public enum Week52Extreme
{
  Both = 0,
  High,
  Low
}
