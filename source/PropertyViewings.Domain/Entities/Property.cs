using PropertyViewings.Domain.Common;

namespace PropertyViewings.Domain.Entities;

public class Property : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}
