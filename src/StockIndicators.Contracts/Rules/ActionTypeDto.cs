// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace StockIndicators.Contracts.Rules;

[JsonConverter(typeof(StringEnumConverter))]
public enum ActionTypeDto
{
  SendNotification,
  DisableSubscription
}
