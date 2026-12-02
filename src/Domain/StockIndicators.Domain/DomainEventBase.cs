// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿namespace StockIndicators.Domain;

public class DomainEventBase : IDomainEvent
{
  public DomainEventBase()
  {
    OccurredOn = DateTime.UtcNow;
  }

  public DateTime OccurredOn { get; }
}