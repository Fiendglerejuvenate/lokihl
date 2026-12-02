// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Domain.Models.Candles;

public interface ICandleProvider
{
  Task<bool> PushAsync(Candle candle, CancellationToken cancellationToken = default);
}