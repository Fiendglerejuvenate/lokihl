// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Application.Configuration.Validation;

public abstract class NotFoundException : Exception
{
  protected NotFoundException(string message) : base(message)
  {
  }
}