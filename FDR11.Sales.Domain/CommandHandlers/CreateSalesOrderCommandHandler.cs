using FDR11.Sales.Domain.Entities;
using FDR11.Sales.SharedKernel.Commands;
using Microsoft.Extensions.Logging;
using Muflone.Persistence;

namespace FDR11.Sales.Domain.CommandHandlers;

public sealed class CreateSalesOrderCommandHandler(IRepository repository, ILoggerFactory loggerFactory)
  : CommandHandlerBaseAsync<CreateSalesOrder>(repository, loggerFactory)
{
  public override async Task ProcessCommand(CreateSalesOrder command, CancellationToken cancellationToken = default)
  {
    var aggregate = SalesOrder.CreateSalesOrder(command.SalesOrderId, command.MessageId, command.SalesOrderNumber,
      command.OrderDate, command.CustomerId, command.CustomerName, command.Rows);
    await Repository.SaveAsync(aggregate, Guid.NewGuid(), cancellationToken);
  }
}