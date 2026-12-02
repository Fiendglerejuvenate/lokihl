// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Domain.Models.Indicators;

namespace StockIndicators.Application.Indicators.Psar;

public class PsarIndicatorResult : IndicatorResult
{
  public double Sar { get; set; }
  public PsarDirection Direction { get; set; }
}

public enum PsarDirection
{
  Bullish = 0,
  Bearish
}
