using PropertyViewings.Application.DTOs;

namespace PropertyViewings.Application.Services.Interfaces;

public interface IViewingService
{
    Task<ViewingDto> BookViewingAsync(BookViewingDto dto);
    Task<List<AvailableSlotDto>> SearchAvailableSlotsAsync(SearchViewingsDto dto);
}
