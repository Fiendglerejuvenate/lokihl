// free signals: https://194-242-56-10.sslip.io/m/gh
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace StockIndicators.Contracts.Rules;

[JsonConverter(typeof(StringEnumConverter))]
public enum ConditionOperatorDto
{
  CrossesAbove,
  CrossesBelow,
  GreaterThan,
  LessThan,
  Equal,
  GreaterThanOrEqual,
  LessThanOrEqual,
  WithinDeviation
}
