// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Contracts.Candles;

/// <summary>
/// Event published by Candle Ingestion service when a batch of candles
/// is received and deduplicated. Consumed by Candle Store and Alert Engine.
/// </summary>
public record CandleBatchEvent(
  DateTime Timestamp,
  CandleDto[] Candles
);
