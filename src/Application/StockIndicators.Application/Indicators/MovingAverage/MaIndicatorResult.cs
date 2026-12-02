// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Domain.Models.Indicators;

namespace StockIndicators.Application.Indicators.MovingAverage;

public class MaIndicatorResult : IndicatorResult
{
  public MaTest Test { get; set; }
  public double Result { get; set; }
}