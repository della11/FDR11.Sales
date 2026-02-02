using FDR11.Sales.SharedKernel.CustomTypes;
using FDR11.Shared.Contracts;
using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;
using Muflone.Messages.Events;

namespace FDR11.Sales.SharedKernel.Events;

public sealed class SalesOrderCreated(SalesOrderId aggregateId, Guid commitId, SalesOrderNumber salesOrderNumber,
	OrderDate orderDate, CustomerId customerId, CustomerName customerName,
	IEnumerable<SalesOrderRowJson> rows) : DomainEvent(aggregateId, commitId)
{
	public readonly SalesOrderId SalesOrderId = aggregateId;
	public readonly SalesOrderNumber SalesOrderNumber = salesOrderNumber;
	public readonly OrderDate OrderDate = orderDate;

	public readonly CustomerId CustomerId = customerId;
	public readonly CustomerName CustomerName = customerName;

	public readonly IEnumerable<SalesOrderRowJson> Rows = rows;
}