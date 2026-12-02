// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Domain.Models.Indicators;

namespace StockIndicators.Application.Indicators.WilliamsR;

public class WilliamsRIndicatorResult : IndicatorResult
{
  public double WilliamsR { get; set; }
  public ZoneState State { get; set; }
}
