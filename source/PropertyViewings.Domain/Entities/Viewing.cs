using PropertyViewings.Domain.Common;

namespace PropertyViewings.Domain.Entities;

public class Viewing : BaseEntity<int>
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DateTime CreatedDate { get; set; }
}
