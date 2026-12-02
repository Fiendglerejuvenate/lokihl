// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Commands;
using StockIndicators.Domain.Models.Instruments;

namespace StockIndicators.Application.Subscriptions.CheckSubscriptions;

public class CheckSubscriptionsCommand : IBackgroundCommand
{
  public IReadOnlySet<InstrumentKey> Instruments { get; }

  public CheckSubscriptionsCommand(IEnumerable<InstrumentKey> instruments) => Instruments = instruments.ToHashSet();
}
