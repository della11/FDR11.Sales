using Muflone.Core;

namespace FDR11.Shared.DomainIds;

public class SupplierId : DomainId
{
  public SupplierId(Guid value) : base(value.ToString())
  {
  }
}