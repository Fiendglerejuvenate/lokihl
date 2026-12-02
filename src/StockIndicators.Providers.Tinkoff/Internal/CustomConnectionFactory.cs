// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Microsoft.Extensions.DependencyInjection;

namespace StockIndicators.Providers.Tinkoff.Internal;

public class CustomConnectionFactory
{
  private readonly IServiceScopeFactory _scopeFactory;

  public CustomConnectionFactory(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

  public CustomConnection Create() => new(_scopeFactory.CreateScope());
}