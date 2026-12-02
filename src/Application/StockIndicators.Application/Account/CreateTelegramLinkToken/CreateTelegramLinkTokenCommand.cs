// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Commands;
using StockIndicators.Contracts.Auth;

namespace StockIndicators.Application.Account.CreateTelegramLinkToken;

public record CreateTelegramLinkTokenCommand(Guid UserId) : ICommand<TelegramLinkDto>;
