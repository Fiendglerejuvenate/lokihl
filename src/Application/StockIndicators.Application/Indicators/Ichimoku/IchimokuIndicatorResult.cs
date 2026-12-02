// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Domain.Models.Indicators;

namespace StockIndicators.Application.Indicators.Ichimoku;

public class IchimokuIndicatorResult : IndicatorResult
{
  public double TenkanSen { get; set; }
  public double KijunSen { get; set; }
  public double SenkouSpanA { get; set; }
  public double SenkouSpanB { get; set; }
  public double ChikouSpan { get; set; }
  public IchimokuPosition Position { get; set; }
}

public enum IchimokuPosition
{
  AboveCloud,
  BelowCloud,
  InsideCloud,
  TKCrossBullish,
  TKCrossBearish
}
