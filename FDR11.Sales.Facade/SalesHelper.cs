using FDR11.Sales.Facade.Validators;
using FDR11.Sales.ReadModel.Dtos;
using FDR11.Sales.ReadModel.Queries;
using FDR11.Sales.ReadModel.Services;
using FDR11.Shared.ReadModel;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace FDR11.Sales.Facade;

public static class SalesHelper
{
	public static IServiceCollection AddSales(this IServiceCollection services)
	{
		services.AddFluentValidationAutoValidation();
		services.AddValidatorsFromAssemblyContaining<SalesOrderContractValidator>();
		services.AddSingleton<ValidationHandler>();

		services.AddScoped<ISalesFacade, SalesFacade>();
		services.AddScoped<ISalesOrderService, SalesOrderService>();
		services.AddScoped<IAvailabilityService, AvailabilityService>();
		services.AddScoped<IQueries<SalesOrder>, SalesOrderQueries>();
		services.AddScoped<IQueries<Availability>, AvailabilityQueries>();

		return services;
	}
}