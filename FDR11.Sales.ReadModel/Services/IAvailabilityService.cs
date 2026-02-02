using FDR11.Shared.CustomTypes;
using FDR11.Shared.DomainIds;

namespace FDR11.Sales.ReadModel.Services;

public interface IAvailabilityService
{
	Task UpdateAvailabilityAsync(BeerId beerId, BeerName beerName, Quantity quantity, CancellationToken cancellationToken = default);
}