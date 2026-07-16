namespace PropertyViewings.Application.DTOs;

public class ViewingDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DateTime CreatedDate { get; set; }
}
