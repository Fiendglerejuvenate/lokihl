// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using MediatR;

namespace StockIndicators.Application.Configuration.DomainEvents;

public interface IDomainEventNotification<out TEventType> : IDomainEventNotification
{
  TEventType? DomainEvent { get; }
}

public interface IDomainEventNotification : INotification
{
  Guid Id { get; }
}