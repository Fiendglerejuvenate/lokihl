// free signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Contracts.Rules;

/// <summary>
/// DTO for a rule group: a set of conditions and nested groups combined with a logical operator.
/// </summary>
public record RuleGroupDto(
  Guid? Id,
  LogicalOperatorDto Operator,
  RuleConditionDto[] Conditions,
  RuleGroupDto[] Groups
);
