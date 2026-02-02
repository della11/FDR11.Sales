using Muflone.Core;

namespace FDR11.Shared.DomainIds;

public class PurchaseOrderId : DomainId
{
  public PurchaseOrderId(Guid value) : base(value.ToString())
  {
  }
}