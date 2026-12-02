// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using StockIndicators.Application.Configuration.Validation;

namespace StockIndicators.Application.Users;

public class UserNotFoundException : NotFoundException
{
  public UserNotFoundException() : base("User not found")
  {
  }
}
