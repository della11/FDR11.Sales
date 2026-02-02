using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;
using Muflone.Messages.Events;

namespace FDR11.Sales.SharedKernel.Events;

public class AvailabilityUpdatedDueToWarehousesNotification(BeerId aggregateId, Guid commitId, BeerName beerName,
	Quantity quantity) : DomainEvent(aggregateId, commitId)
{
	public readonly BeerId BeerId = aggregateId;
	public readonly BeerName BeerName = beerName;
	public readonly Quantity Quantity = quantity;
}