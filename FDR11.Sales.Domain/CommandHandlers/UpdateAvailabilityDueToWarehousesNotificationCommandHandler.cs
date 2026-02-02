using FDR11.Sales.Domain.Entities;
using FDR11.Sales.SharedKernel.Commands;
using Microsoft.Extensions.Logging;
using Muflone.Persistence;

namespace FDR11.Sales.Domain.CommandHandlers;

public sealed class UpdateAvailabilityDueToWarehousesNotificationCommandHandler(
  IRepository repository, ILoggerFactory loggerFactory)
  : CommandHandlerBaseAsync<UpdateAvailabilityDueToWarehousesNotification>(repository, loggerFactory)
{
  public override async Task ProcessCommand(UpdateAvailabilityDueToWarehousesNotification command,
    CancellationToken cancellationToken = default)
  {
    try
    {
      var aggregate = await Repository.GetByIdAsync<Availability>(command.BeerId, cancellationToken);
      aggregate.UpdateAvailability(command.Quantity, command.MessageId);
    }
    catch
    {
      // I'm lazy, I don't want to handle the exception
      var aggregate = Availability.CreateAvailability(command.BeerId, command.BeerName, command.Quantity, command.MessageId);
      await Repository.SaveAsync(aggregate, Guid.NewGuid(), cancellationToken);
    }
  }
}