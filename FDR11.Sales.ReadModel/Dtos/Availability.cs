using FDR11.Shared.Contracts;
using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;
using FDR11.Shared.Entities;

namespace FDR11.Sales.ReadModel.Dtos;

public class Availability : EntityBase
{
	public string BeerId { get; private set; } = string.Empty;
	public string BeerName { get; private set; } = string.Empty;

	public Quantity Quantity { get; private set; } = new(0, string.Empty);

	protected Availability()
	{
	}

	public static Availability Create(BeerId beerId, BeerName beerName, Quantity quantity)
	{
		return new Availability(beerId.Value.ToString(), beerName.Value, quantity);
	}

	private Availability(string beerId, string beerName, Quantity quantity)
	{
		Id = beerId;

		BeerId = beerId;
		BeerName = beerName;
		Quantity = quantity;
	}

	public BeerAvailabilityJson ToJson() => new(Id, BeerName,
		new Shared.CustomTypes.Availability(0, Quantity.Value, Quantity.UnitOfMeasure));
}