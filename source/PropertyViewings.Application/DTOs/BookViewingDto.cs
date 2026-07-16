namespace PropertyViewings.Application.DTOs;

public class BookViewingDto
{
    public int PropertyId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
}
