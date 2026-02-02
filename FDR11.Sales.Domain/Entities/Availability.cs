using FDR11.Sales.SharedKernel.Events;
using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;
using Muflone.Core;

namespace FDR11.Sales.Domain.Entities;

public class Availability : AggregateRoot
{
	internal BeerId _beerId;
	internal BeerName _beerName;
	internal Quantity _quantity;

	protected Availability()
	{
	}

	internal static Availability CreateAvailability(BeerId beerId, BeerName beerName, Quantity quantity, Guid correlationId)
	{
		return new Availability(beerId, beerName, quantity, correlationId);
	}

	private Availability(BeerId beerId, BeerName beerName, Quantity quantity, Guid correlationId)
	{
		RaiseEvent(new AvailabilityUpdatedDueToWarehousesNotification(beerId, correlationId, beerName, quantity));
	}

	private void Apply(AvailabilityUpdatedDueToWarehousesNotification @event)
	{
		Id = @event.BeerId;

		_beerId = @event.BeerId;
		_beerName = @event.BeerName;
		_quantity = @event.Quantity;
	}

	internal void UpdateAvailability(Quantity quantity, Guid correlationId)
	{
		quantity = _quantity with { Value = _quantity.Value + quantity.Value };
		RaiseEvent(new AvailabilityUpdatedDueToWarehousesNotification(_beerId, correlationId, _beerName, quantity));
	}
}