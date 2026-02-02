using Microsoft.OpenApi;

namespace FDR11.Sales.Rest.Modules;

public sealed class SwaggerModule : IModule
{
	public bool IsEnabled => true;
	public int Order => 0;

	public IServiceCollection RegisterModule(WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi();
        builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen(setup => setup.SwaggerDoc("v1", new OpenApiInfo()
		{
			Description = "FDR11 Sales",
			Title = "FDR11 Sales API",
			Version = "v1",
			Contact = new OpenApiContact
			{
				Name = "FDR11 Sales"
			}
		}));

		return builder.Services;
	}

	public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints) => endpoints;
}