using FDR11.Sales.ReadModel.Services;
using FDR11.Sales.SharedKernel.Events;
using Microsoft.Extensions.Logging;

namespace FDR11.Sales.ReadModel.EventHandlers;

public sealed class SalesOrderCreatedEventHandlerAsync(ILoggerFactory loggerFactory,
		ISalesOrderService salesOrderService)
	: DomainEventHandlerBase<SalesOrderCreated>(loggerFactory)
{
	public override async Task HandleAsync(SalesOrderCreated @event, CancellationToken cancellationToken = new())
	{
		try
		{
			await salesOrderService.CreateSalesOrderAsync(@event.SalesOrderId, @event.SalesOrderNumber, @event.CustomerId,
				@event.CustomerName, @event.OrderDate, @event.Rows, cancellationToken);
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Error handling sales order created event");
			throw;
		}
	}
}