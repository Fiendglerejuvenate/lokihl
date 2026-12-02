// free signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Validation;

namespace StockIndicators.Application.Rules;

public class RuleNotFoundException : NotFoundException
{
  public RuleNotFoundException() : base("Rule not found")
  {
  }
}
