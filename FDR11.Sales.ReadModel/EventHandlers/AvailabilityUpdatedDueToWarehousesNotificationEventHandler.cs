using FDR11.Sales.ReadModel.Services;
using FDR11.Sales.SharedKernel.Events;
using Microsoft.Extensions.Logging;

namespace FDR11.Sales.ReadModel.EventHandlers;

public sealed class AvailabilityUpdatedDueToWarehousesNotificationEventHandler(ILoggerFactory loggerFactory, IAvailabilityService availabilityService) : DomainEventHandlerBase<AvailabilityUpdatedDueToWarehousesNotification>(loggerFactory)
{
	public override async Task HandleAsync(AvailabilityUpdatedDueToWarehousesNotification @event,
		CancellationToken cancellationToken = new())
	{
		cancellationToken.ThrowIfCancellationRequested();

		await availabilityService.UpdateAvailabilityAsync(@event.BeerId, @event.BeerName, @event.Quantity, cancellationToken);
	}
}