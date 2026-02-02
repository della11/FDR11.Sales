using FDR11.Sales.ReadModel.Dtos;
using FDR11.Sales.SharedKernel.Commands;
using FDR11.Sales.SharedKernel.CustomTypes;
using FDR11.Shared.Contracts;
using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;
using FDR11.Shared.Entities;
using FDR11.Shared.ReadModel;
using Muflone.Persistence;

namespace FDR11.Sales.Facade;

public sealed class SalesFacade(IServiceBus serviceBus,
	IQueries<SalesOrder> orderQueries) : ISalesFacade
{
	public async Task<string> CreateOrderAsync(SalesOrderJson body, CancellationToken cancellationToken)
	{
		if (body.SalesOrderId.Equals(string.Empty))
			body = body with { SalesOrderId = Guid.NewGuid().ToString() };

		CreateSalesOrder command = new(new SalesOrderId(new Guid(body.SalesOrderId)),
						Guid.NewGuid(), new SalesOrderNumber(body.SalesOrderNumber), new OrderDate(body.OrderDate),
									new CustomerId(body.CustomerId), new CustomerName(body.CustomerName), body.Rows);
		await serviceBus.SendAsync(command, cancellationToken);

		return body.SalesOrderId;
	}

	public async Task<PagedResult<SalesOrderJson>> GetOrdersAsync(CancellationToken cancellationToken)
	{
		var salesOrders = await orderQueries.GetByFilterAsync(null, 0, 100, cancellationToken);

		return salesOrders.TotalRecords > 0
			? new PagedResult<SalesOrderJson>(salesOrders.Results.Select(r => r.ToJson()), salesOrders.Page, salesOrders.PageSize, salesOrders.TotalRecords)
			: new PagedResult<SalesOrderJson>(Enumerable.Empty<SalesOrderJson>(), 0, 0, 0);
	}
}