using FDR11.Shared.CustomTypes;

namespace FDR11.Sales.SharedKernel.Contracts;

public record BeerAvailabilityJson(string BeerId, string BeerName, Quantity Quantity);