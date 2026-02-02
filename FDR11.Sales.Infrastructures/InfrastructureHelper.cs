using FDR11.Sales.Infrastructures.MongoDb;
using FDR11.Sales.Infrastructures.RabbitMq;
using Microsoft.Extensions.DependencyInjection;
using Muflone.Eventstore.gRPC;
using Muflone.Saga.Persistence.MongoDb;

namespace FDR11.Sales.Infrastructures;

public static class InfrastructureHelper
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services,
    MongoDbSettings mongoDbSettings,
    RabbitMqSettings rabbitMqSettings,
    EventStoreSettings eventStoreSettings)
  {
    services.AddSalesMongoDb(mongoDbSettings);
    services.AddMongoSagaStateRepository(new MongoSagaStateRepositoryOptions(mongoDbSettings.ConnectionString, mongoDbSettings.DatabaseName));

    services.AddMufloneEventStore(eventStoreSettings.ConnectionString);

    services.AddRabbitMqForSalesModule(rabbitMqSettings);

    return services;
  }
}