using FDR11.Shared.Contracts;
using FDR11.Shared.Entities;

namespace FDR11.Sales.Facade;

public interface ISalesFacade
{
	Task<string> CreateOrderAsync(SalesOrderJson body, CancellationToken cancellationToken);
	Task<PagedResult<SalesOrderJson>> GetOrdersAsync(CancellationToken cancellationToken);
}