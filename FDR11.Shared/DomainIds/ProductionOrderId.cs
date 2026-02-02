using Muflone.Core;

namespace FDR11.Shared.DomainIds;

public sealed class ProductionOrderId : DomainId
{
  public ProductionOrderId(Guid value) : base(value.ToString())
  {
  }
}