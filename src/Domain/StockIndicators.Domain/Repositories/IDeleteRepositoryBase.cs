// free signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Domain.Repositories;

public interface IDeleteRepositoryBase<TEntity, in TId> where TId : notnull
{
  Task DeleteAsync(TId id, CancellationToken cancellationToken);
}