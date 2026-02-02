using Muflone.Core;

namespace FDR11.Shared.DomainIds;

public sealed class OrderId : DomainId
{
  public OrderId(Guid value) : base(value.ToString())
  {
  }
}