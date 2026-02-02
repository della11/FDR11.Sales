using FDR11.Sales.Infrastructures;
using FDR11.Sales.Infrastructures.MongoDb;
using FDR11.Sales.Infrastructures.RabbitMq;

namespace FDR11.Sales.Rest.Modules;

public class InfrastructureModule : IModule
{
	public bool IsEnabled => true;
	public int Order => 90;

	public IServiceCollection RegisterModule(WebApplicationBuilder builder)
	{
		var mongoDbSettings = builder.Configuration.GetSection("FDR:MongoDbSettings")
			.Get<MongoDbSettings>()!;

		var rabbitMqSettings = builder.Configuration.GetSection("FDR:RabbitMQ")
			.Get<RabbitMqSettings>()!;

		var eventStoreSettings = builder.Configuration.GetSection("FDR:EventStore")
		.Get<EventStoreSettings>()!;

		builder.Services.AddInfrastructure(mongoDbSettings, rabbitMqSettings, eventStoreSettings);

		return builder.Services;
	}

	public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints) => endpoints;
}