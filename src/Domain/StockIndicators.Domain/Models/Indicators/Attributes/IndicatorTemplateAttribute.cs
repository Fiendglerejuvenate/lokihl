// free signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Domain.Models.Indicators.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class IndicatorTemplateAttribute : Attribute
{
  public Type Template { get; }

  public IndicatorTemplateAttribute(Type template) => Template = template;
}