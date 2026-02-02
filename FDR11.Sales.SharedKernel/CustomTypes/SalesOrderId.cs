using Muflone.Core;

namespace FDR11.Sales.SharedKernel.CustomTypes;

public sealed class SalesOrderId : DomainId
{
  public SalesOrderId(Guid value) : base(value.ToString())
  {
  }
}