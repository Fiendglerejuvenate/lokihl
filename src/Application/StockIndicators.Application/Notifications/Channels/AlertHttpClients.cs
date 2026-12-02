// free signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Application.Notifications.Channels;

/// <summary>
/// Named HttpClient for user-targeted alert deliveries (generic webhook, Discord, WhatsApp Graph API).
/// </summary>
public static class AlertHttpClients
{
  public const string Delivery = "alert-delivery";
}
