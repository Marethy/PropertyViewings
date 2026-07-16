using Mapster;
using Microsoft.EntityFrameworkCore;
using PropertyViewings.Application.DTOs;
using PropertyViewings.Application.Exceptions;
using PropertyViewings.Application.Services.Interfaces;
using PropertyViewings.Domain.Entities;
using PropertyViewings.Domain.Interfaces;

namespace PropertyViewings.Application.Services;

public class ViewingService : IViewingService
{
    private static readonly TimeOnly BusinessStart = new(9, 0);
    private static readonly TimeOnly BusinessEnd = new(20, 0);
    private const int SlotDurationMinutes = 30;

    private readonly IUnitOfWork _unitOfWork;

    public ViewingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ViewingDto> BookViewingAsync(BookViewingDto dto)
    {
        var property = await _unitOfWork.GetRepository<Property, int>()
            .GetOneAsync(p => p.Id == dto.PropertyId);
        if (property is null)
            throw new NotFoundException($"Property {dto.PropertyId} not found.");

        if (dto.StartTime.Second != 0 || dto.StartTime.Millisecond != 0 || dto.StartTime.Minute % 30 != 0)
            throw new BadRequestException("Start time must be on a :00 or :30 grid boundary (e.g. 09:00, 09:30).");

        var startTimeOnly = TimeOnly.FromDateTime(dto.StartTime);
        var endTimeOnly = startTimeOnly.AddMinutes(SlotDurationMinutes);
        if (startTimeOnly < BusinessStart || endTimeOnly > BusinessEnd)
            throw new BadRequestException(
                $"Slot must be within business hours ({BusinessStart}–{BusinessEnd}). Last valid start is 19:30.");

        var isAvailable = await IsSlotAvailableAsync(dto.PropertyId, dto.StartTime);
        if (!isAvailable)
            throw new ConflictException("This viewing slot is already booked.");

        var viewing = new Viewing
        {
            PropertyId = dto.PropertyId,
            UserId = dto.UserId,
            StartTime = dto.StartTime,
            EndTime = dto.StartTime.AddMinutes(SlotDurationMinutes),
            CreatedDate = DateTime.UtcNow
        };

        try
        {
            await _unitOfWork.GetRepository<Viewing, int>().AddAsync(viewing);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new ConflictException("This viewing slot was just taken by another booking.");
        }

        return viewing.Adapt<ViewingDto>();
    }

    public async Task<List<AvailableSlotDto>> SearchAvailableSlotsAsync(SearchViewingsDto dto)
    {
        var fromDateTime = dto.FromDate.ToDateTime(BusinessStart);
        var toDateTime = dto.ToDate.ToDateTime(new TimeOnly(19, 30));

        var bookedStarts = await _unitOfWork.GetRepository<Viewing, int>()
            .GetQueryAsync()
            .Where(v => v.PropertyId == dto.PropertyId
                        && v.StartTime >= fromDateTime
                        && v.StartTime <= toDateTime)
            .Select(v => v.StartTime)
            .ToListAsync();

        var bookedSet = new HashSet<DateTime>(bookedStarts);
        var available = new List<AvailableSlotDto>();

        for (var date = dto.FromDate; date <= dto.ToDate; date = date.AddDays(1))
        {
            var lastStart = date.ToDateTime(new TimeOnly(19, 30));

            for (var slot = date.ToDateTime(BusinessStart); slot <= lastStart; slot = slot.AddMinutes(SlotDurationMinutes))
            {
                if (!bookedSet.Contains(slot))
                    available.Add(new AvailableSlotDto { StartTime = slot, EndTime = slot.AddMinutes(SlotDurationMinutes) });
            }
        }

        return available;
    }

    private async Task<bool> IsSlotAvailableAsync(int propertyId, DateTime startTime)
    {
        var existing = await _unitOfWork.GetRepository<Viewing, int>()
            .GetOneAsync(v => v.PropertyId == propertyId && v.StartTime == startTime);
        return existing is null;
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? ex.Message;
        return msg.Contains("duplicate key", StringComparison.OrdinalIgnoreCase);
    }
}
