// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Abstract;

public interface ITimeLimiter
{
  Task WaitAsync(CancellationToken cancellationToken);
}