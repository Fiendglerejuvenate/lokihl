// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Contracts.Rules;

/// <summary>
/// Full rule: WHEN group + THEN-true / THEN-false actions.
/// </summary>
public record RuleDto(
  Guid Id,
  string Name,
  RuleGroupDto When,
  RuleActionDto[] ThenTrue,
  RuleActionDto[] ThenFalse
);
