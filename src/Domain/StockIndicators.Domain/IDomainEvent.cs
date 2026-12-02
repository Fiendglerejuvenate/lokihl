// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using MediatR;

namespace StockIndicators.Domain;

public interface IDomainEvent : INotification
{
  DateTime OccurredOn { get; }
}