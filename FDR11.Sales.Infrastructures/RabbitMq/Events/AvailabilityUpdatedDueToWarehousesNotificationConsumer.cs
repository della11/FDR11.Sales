using FDR11.Sales.ReadModel.EventHandlers;
using FDR11.Sales.ReadModel.Services;
using FDR11.Sales.SharedKernel.Events;
using Microsoft.Extensions.Logging;
using Muflone.Messages.Events;
using Muflone.Transport.RabbitMQ.Abstracts;
using Muflone.Transport.RabbitMQ.Consumers;

namespace FDR11.Sales.Infrastructures.RabbitMq.Events;

public sealed class AvailabilityUpdatedDueToWarehousesNotificationConsumer(IAvailabilityService availabilityService,
    IRabbitMQConnectionFactory connectionFactory, ILoggerFactory loggerFactory)
  : DomainEventsConsumerBase<AvailabilityUpdatedDueToWarehousesNotification>(connectionFactory, loggerFactory)
{
  protected override IEnumerable<IDomainEventHandlerAsync<AvailabilityUpdatedDueToWarehousesNotification>> HandlersAsync { get; } = new List<IDomainEventHandlerAsync<AvailabilityUpdatedDueToWarehousesNotification>>
  {
    new AvailabilityUpdatedDueToWarehousesNotificationEventHandler(loggerFactory, availabilityService)
  };
}