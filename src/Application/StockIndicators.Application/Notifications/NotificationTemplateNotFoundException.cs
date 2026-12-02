// free signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Validation;

namespace StockIndicators.Application.Notifications;

public class NotificationTemplateNotFoundException : NotFoundException
{
  public NotificationTemplateNotFoundException() : base("Notification template not found")
  {
  }
}
