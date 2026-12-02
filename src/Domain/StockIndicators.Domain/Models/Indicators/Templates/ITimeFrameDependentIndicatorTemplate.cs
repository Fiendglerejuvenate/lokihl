// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Domain.Models.Candles;

namespace StockIndicators.Domain.Models.Indicators.Templates;

public interface ITimeFrameDependentIndicatorTemplate : IIndicatorTemplate
{
  public TimeFrame TimeFrame { get; set; }
}