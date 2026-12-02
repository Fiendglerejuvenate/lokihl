// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Data.Common;

namespace StockIndicators.Application.Configuration.Data;

public interface ISqlConnectionFactory
{
  Task<DbConnection> GetOpenConnectionAsync(CancellationToken cancellationToken = default);
}