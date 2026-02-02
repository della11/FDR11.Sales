using FDR11.Shared.CustomTypes;

namespace FDR11.Shared.Contracts;

public record BeerAvailabilityJson(string BeerId, string BeerName, Availability Availability);