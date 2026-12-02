// free signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Abstract.Models;

namespace StockIndicators.Abstract;

public interface IProvider
{
  ProviderCode ProviderCode { get; }
}