using FDR11.Sales.ReadModel.EventHandlers;
using FDR11.Sales.ReadModel.Services;
using FDR11.Sales.SharedKernel.Events;
using Microsoft.Extensions.Logging;
using Muflone;
using Muflone.Messages.Events;
using Muflone.Transport.RabbitMQ.Abstracts;
using Muflone.Transport.RabbitMQ.Consumers;

namespace FDR11.Sales.Infrastructures.RabbitMq.Events;

public sealed class SalesOrderCreatedConsumer : DomainEventsConsumerBase<SalesOrderCreated>
{
  protected override IEnumerable<IDomainEventHandlerAsync<SalesOrderCreated>> HandlersAsync { get; }

  public SalesOrderCreatedConsumer(ISalesOrderService salesOrderService, IEventBus eventBus,
    IRabbitMQConnectionFactory connectionFactory, ILoggerFactory loggerFactory) : base(connectionFactory, loggerFactory)
  {
    HandlersAsync = new List<DomainEventHandlerAsync<SalesOrderCreated>>
    {
      new SalesOrderCreatedEventHandlerAsync(loggerFactory, salesOrderService)
    };
  }
}