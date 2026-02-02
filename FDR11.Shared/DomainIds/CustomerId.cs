using Muflone.Core;

namespace FDR11.Shared.DomainIds;

public sealed class CustomerId : DomainId
{
  public CustomerId(Guid value) : base(value.ToString())
  {
  }
}