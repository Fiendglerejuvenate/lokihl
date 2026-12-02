// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using MediatR;

namespace StockIndicators.Application.Configuration.Queries;

public interface IQuery<out TResult> : IRequest<TResult>;