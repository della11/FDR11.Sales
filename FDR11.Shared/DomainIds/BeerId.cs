using Muflone.Core;

namespace FDR11.Shared.DomainIds;

public class BeerId : DomainId
{
  public BeerId(Guid value) : base(value.ToString())
  {
  }
}