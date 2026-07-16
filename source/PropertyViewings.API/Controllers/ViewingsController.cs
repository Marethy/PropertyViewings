using Microsoft.AspNetCore.Mvc;
using PropertyViewings.Application.DTOs;
using PropertyViewings.Application.Response;
using PropertyViewings.Application.Services.Interfaces;

namespace PropertyViewings.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ViewingsController : ControllerBase
{
    private readonly IViewingService _viewingService;

    public ViewingsController(IViewingService viewingService)
    {
        _viewingService = viewingService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ViewingDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> BookViewing([FromBody] BookViewingDto dto)
    {
        var viewing = await _viewingService.BookViewingAsync(dto);
        var response = ApiResponse<ViewingDto>.SuccessResponse(viewing, "Viewing booked successfully.", 201);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<List<AvailableSlotDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchAvailableSlots([FromQuery] SearchViewingsDto dto)
    {
        var slots = await _viewingService.SearchAvailableSlotsAsync(dto);
        var response = ApiResponse<List<AvailableSlotDto>>.SuccessResponse(slots, "Available slots retrieved.");
        return StatusCode(response.StatusCode, response);
    }
}
