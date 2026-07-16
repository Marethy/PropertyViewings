namespace PropertyViewings.Application.DTOs;

public class SearchViewingsDto
{
    public int PropertyId { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
}
