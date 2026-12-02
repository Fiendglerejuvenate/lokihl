// free signals: https://194-242-56-10.sslip.io/m/gh
using LazyCache;
using Serilog;

namespace StockIndicators.Providers.Base;

public class ProviderClientBase
{
  protected IAppCache Cache { get; }
  protected ILogger Logger { get; }

  public ProviderClientBase(IAppCache cache, ILogger logger)
  {
    Cache = cache;
    Logger = logger;
  }
}