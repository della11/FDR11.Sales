using FDR11.Sales.Facade;
using FDR11.Sales.Facade.Endpoints;

namespace FDR11.Sales.Rest.Modules;

public class SalesModule : IModule
{
	public bool IsEnabled => true;
	public int Order => 0;

	public IServiceCollection RegisterModule(WebApplicationBuilder builder) => builder.Services.AddSales();

	public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints) => endpoints.MapSalesEndpoints();
}