// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Providers.Base.Exchange;

public class ExchangeSessionWindow
{
  public string? Name { get; set; }
  public TimeSpan Open { get; set; }
  public TimeSpan Close { get; set; }
}
