using FDR11.Sales.SharedKernel.CustomTypes;
using FDR11.Shared.Contracts;
using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;
using FDR11.Shared.Entities;

namespace FDR11.Sales.ReadModel.Services;

public interface ISalesOrderService
{
	Task CreateSalesOrderAsync(SalesOrderId salesOrderId, SalesOrderNumber salesOrderNumber, CustomerId customerId,
		CustomerName customeName, OrderDate orderDate, IEnumerable<SalesOrderRowJson> rows, CancellationToken cancellationToken);

	Task<PagedResult<SalesOrderJson>> GetSalesOrdersAsync(int page, int pageSize, CancellationToken cancellationToken);
	Task CompleteSalesOrderAsync(SalesOrderId eventSalesOrderId, CancellationToken cancellationToken);
}