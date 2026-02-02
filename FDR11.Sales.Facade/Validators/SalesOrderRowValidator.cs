using FDR11.Shared.Contracts;
using FluentValidation;

namespace FDR11.Sales.Facade.Validators;

public class SalesOrderRowValidator : AbstractValidator<SalesOrderRowJson>
{
	public SalesOrderRowValidator()
	{
		RuleFor(v => v.BeerId).NotEmpty();
		RuleFor(v => v.BeerName).NotEmpty();
		RuleFor(v => v.Quantity.Value).GreaterThan(0);
		RuleFor(v => v.Quantity.UnitOfMeasure).NotEmpty();
		RuleFor(v => v.Price.Value).GreaterThan(0);
		RuleFor(v => v.Price.Currency).NotEmpty();
	}
}