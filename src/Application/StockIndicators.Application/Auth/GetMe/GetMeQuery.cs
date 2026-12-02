// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Queries;
using StockIndicators.Contracts.Auth;

namespace StockIndicators.Application.Auth.GetMe;

public record GetMeQuery(Guid UserId) : IQuery<AuthProfileDto>;
