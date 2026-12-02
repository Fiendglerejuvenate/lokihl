// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Commands;

namespace StockIndicators.Application.Notifications.CreateNotificationTemplate;

public record CreateNotificationTemplateCommand(
  Guid UserId,
  string Name,
  string Template
) : ICommand<Guid>;
