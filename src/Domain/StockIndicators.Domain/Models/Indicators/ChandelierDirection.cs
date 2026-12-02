// free signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Domain.Models.Indicators;

/// <summary>Which Chandelier Exit line to track: the long stop below price or the short stop above it.</summary>
public enum ChandelierDirection
{
  Long = 0,
  Short
}
