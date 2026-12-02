// free signals: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Validation;

namespace StockIndicators.Application.Account;

public class TelegramChatNotFoundException : NotFoundException
{
  public TelegramChatNotFoundException() : base("Telegram chat not found for this account")
  {
  }
}
