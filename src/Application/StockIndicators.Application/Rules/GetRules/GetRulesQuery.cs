// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Queries;
using StockIndicators.Contracts.Rules;

namespace StockIndicators.Application.Rules.GetRules;

public class GetRulesQuery : IQuery<List<RuleDto>>
{
  public Guid UserId { get; }

  public GetRulesQuery(Guid userId) => UserId = userId;
}
