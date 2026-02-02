using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;
using Muflone.Messages.Events;

namespace FDR11.Shared.Messages.Sagas;

public sealed class BeerAvailabilityCommunicated : IntegrationEvent
{
	public readonly BeerId BeerId;
	public readonly Availability Availability;

	public BeerAvailabilityCommunicated(BeerId aggregateId, Guid correlationId, Availability availability) : base(aggregateId, correlationId)
	{
		BeerId = aggregateId;
		Availability = availability;
	}
}