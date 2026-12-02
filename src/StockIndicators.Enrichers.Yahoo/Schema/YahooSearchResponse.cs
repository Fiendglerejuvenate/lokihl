// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using Newtonsoft.Json;

namespace StockIndicators.Enrichers.Yahoo.Schema;

public class YahooSearchResponse
{
  [JsonProperty("count")]
  public int Count { get; set; }

  [JsonProperty("quotes")]
  public YahooSearchQuote[] Quotes { get; set; } = [];
}
