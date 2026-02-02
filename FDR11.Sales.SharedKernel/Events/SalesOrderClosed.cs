using FDR11.Sales.SharedKernel.CustomTypes;
using Muflone.Messages.Events;

namespace FDR11.Sales.SharedKernel.Events;

public sealed class SalesOrderClosed(SalesOrderId aggregateId, Guid correlationId) : DomainEvent(aggregateId, correlationId)
{
	public readonly SalesOrderId SalesOrderId = aggregateId;
}