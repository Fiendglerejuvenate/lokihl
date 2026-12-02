// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Validation;

namespace StockIndicators.Application.Subscriptions.GetSubscription;

public class SubscriptionNotFoundException : NotFoundException
{
  public SubscriptionNotFoundException() : base("Subscription not found")
  {
  }
}