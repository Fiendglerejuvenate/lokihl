// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using StockIndicators.Application.Configuration.Commands;

namespace StockIndicators.Application.Notifications.DeleteNotificationTemplate;

public record DeleteNotificationTemplateCommand(
  Guid UserId,
  Guid Id
) : ICommand<Unit>;
