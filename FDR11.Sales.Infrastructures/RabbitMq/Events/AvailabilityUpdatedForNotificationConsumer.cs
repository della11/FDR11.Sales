using FDR11.Sales.Acl;
using FDR11.Sales.SharedKernel.Events;
using Microsoft.Extensions.Logging;
using Muflone.Messages.Events;
using Muflone.Persistence;
using Muflone.Transport.RabbitMQ.Abstracts;
using Muflone.Transport.RabbitMQ.Consumers;

namespace FDR11.Sales.Infrastructures.RabbitMq.Events;

public sealed class AvailabilityUpdatedForNotificationConsumer(IServiceBus serviceBus,
    IRabbitMQConnectionFactory mufloneConnectionFactory, ILoggerFactory loggerFactory)
  : IntegrationEventsConsumerBase<AvailabilityUpdatedForNotification>(mufloneConnectionFactory, loggerFactory)
{
  protected override IEnumerable<IIntegrationEventHandlerAsync<AvailabilityUpdatedForNotification>> HandlersAsync { get; } = new List<IIntegrationEventHandlerAsync<AvailabilityUpdatedForNotification>>
  {
    new AvailabilityUpdatedForNotificationEventHandler(loggerFactory, serviceBus)
  };
}