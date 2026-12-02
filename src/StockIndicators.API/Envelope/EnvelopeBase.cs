// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using Newtonsoft.Json;

namespace StockIndicators.Envelope;

public abstract class EnvelopeBase
{
  [JsonProperty(Order = -2)]
  public int? StatusCode { get; set; }
}