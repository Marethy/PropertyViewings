using System.Linq.Expressions;
using FluentAssertions;
using Moq;
using PropertyViewings.Application.DTOs;
using PropertyViewings.Application.Exceptions;
using PropertyViewings.Application.Services;
using PropertyViewings.Domain.Entities;
using PropertyViewings.Domain.Interfaces;
using PropertyViewings.UnitTest.Helpers;

namespace PropertyViewings.UnitTest.Services;

public class ViewingServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IRepository<Property, int>> _propertyRepoMock = new();
    private readonly Mock<IRepository<Viewing, int>> _viewingRepoMock = new();
    private readonly ViewingService _sut;

    private static readonly Property ExistingProperty = new() { Id = 1, Name = "Test House", Address = "1 Test St" };

    public ViewingServiceTests()
    {
        _uowMock.Setup(u => u.GetRepository<Property, int>()).Returns(_propertyRepoMock.Object);
        _uowMock.Setup(u => u.GetRepository<Viewing, int>()).Returns(_viewingRepoMock.Object);
        _sut = new ViewingService(_uowMock.Object);
    }

    [Fact]
    public async Task BookViewingAsync_ValidSlot_ReturnsViewingDto()
    {
        // Arrange
        var dto = new BookViewingDto { PropertyId = 1, UserId = "user-1", StartTime = new DateTime(2024, 6, 1, 10, 0, 0) };
        _propertyRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Property, bool>>>()))
            .ReturnsAsync(ExistingProperty);
        _viewingRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Viewing, bool>>>()))
            .ReturnsAsync((Viewing?)null);
        _viewingRepoMock.Setup(r => r.AddAsync(It.IsAny<Viewing>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.BookViewingAsync(dto);

        // Assert
        result.PropertyId.Should().Be(1);
        result.UserId.Should().Be("user-1");
        result.StartTime.Should().Be(dto.StartTime);
        result.EndTime.Should().Be(dto.StartTime.AddMinutes(30));
    }

    [Fact]
    public async Task BookViewingAsync_PropertyNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var dto = new BookViewingDto { PropertyId = 99, UserId = "user-1", StartTime = new DateTime(2024, 6, 1, 10, 0, 0) };
        _propertyRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Property, bool>>>()))
            .ReturnsAsync((Property?)null);

        // Act
        Func<Task> act = () => _sut.BookViewingAsync(dto);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Theory]
    [InlineData(10, 15, 0)]
    [InlineData(10, 1, 0)]
    [InlineData(10, 0, 30)]
    public async Task BookViewingAsync_NotGridAligned_ThrowsBadRequestException(int hour, int minute, int second)
    {
        // Arrange
        var dto = new BookViewingDto
        {
            PropertyId = 1,
            UserId = "user-1",
            StartTime = new DateTime(2024, 6, 1, hour, minute, second)
        };
        _propertyRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Property, bool>>>()))
            .ReturnsAsync(ExistingProperty);

        // Act
        Func<Task> act = () => _sut.BookViewingAsync(dto);

        // Assert
        await act.Should().ThrowAsync<BadRequestException>()
            .WithMessage("*grid*");
    }

    [Theory]
    [InlineData(8, 30, 0)]
    [InlineData(20, 0, 0)]
    public async Task BookViewingAsync_OutsideBusinessHours_ThrowsBadRequestException(int hour, int minute, int second)
    {
        // Arrange
        var dto = new BookViewingDto
        {
            PropertyId = 1,
            UserId = "user-1",
            StartTime = new DateTime(2024, 6, 1, hour, minute, second)
        };
        _propertyRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Property, bool>>>()))
            .ReturnsAsync(ExistingProperty);

        // Act
        Func<Task> act = () => _sut.BookViewingAsync(dto);

        // Assert
        await act.Should().ThrowAsync<BadRequestException>()
            .WithMessage("*business hours*");
    }

    [Fact]
    public async Task BookViewingAsync_At1930_IsLastValidSlot()
    {
        // Arrange
        var dto = new BookViewingDto { PropertyId = 1, UserId = "user-1", StartTime = new DateTime(2024, 6, 1, 19, 30, 0) };
        _propertyRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Property, bool>>>()))
            .ReturnsAsync(ExistingProperty);
        _viewingRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Viewing, bool>>>()))
            .ReturnsAsync((Viewing?)null);
        _viewingRepoMock.Setup(r => r.AddAsync(It.IsAny<Viewing>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.BookViewingAsync(dto);

        // Assert
        result.EndTime.Should().Be(new DateTime(2024, 6, 1, 20, 0, 0));
    }

    [Fact]
    public async Task BookViewingAsync_SlotAlreadyBooked_ThrowsConflictException()
    {
        // Arrange
        var dto = new BookViewingDto { PropertyId = 1, UserId = "user-1", StartTime = new DateTime(2024, 6, 1, 10, 0, 0) };
        _propertyRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Property, bool>>>()))
            .ReturnsAsync(ExistingProperty);
        _viewingRepoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Viewing, bool>>>()))
            .ReturnsAsync(new Viewing { Id = 5, PropertyId = 1, StartTime = dto.StartTime });

        // Act
        Func<Task> act = () => _sut.BookViewingAsync(dto);

        // Assert
        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task SearchAvailableSlotsAsync_NoBookings_ReturnsAllSlots()
    {
        // Arrange
        var dto = new SearchViewingsDto
        {
            PropertyId = 1,
            FromDate = new DateOnly(2024, 6, 1),
            ToDate = new DateOnly(2024, 6, 1)
        };
        _viewingRepoMock.Setup(r => r.GetQueryAsync())
            .Returns(new TestAsyncEnumerable<Viewing>(Enumerable.Empty<Viewing>()));

        // Act
        var result = await _sut.SearchAvailableSlotsAsync(dto);

        // Assert
        result.Should().HaveCount(22);
        result.First().StartTime.Should().Be(new DateTime(2024, 6, 1, 9, 0, 0));
        result.Last().StartTime.Should().Be(new DateTime(2024, 6, 1, 19, 30, 0));
        result.Last().EndTime.Should().Be(new DateTime(2024, 6, 1, 20, 0, 0));
    }

    [Fact]
    public async Task SearchAvailableSlotsAsync_OneBooked_ExcludesThatSlot()
    {
        // Arrange
        var bookedStart = new DateTime(2024, 6, 1, 10, 0, 0);
        var dto = new SearchViewingsDto
        {
            PropertyId = 1,
            FromDate = new DateOnly(2024, 6, 1),
            ToDate = new DateOnly(2024, 6, 1)
        };
        _viewingRepoMock.Setup(r => r.GetQueryAsync())
            .Returns(new TestAsyncEnumerable<Viewing>([new Viewing { PropertyId = 1, StartTime = bookedStart }]));

        // Act
        var result = await _sut.SearchAvailableSlotsAsync(dto);

        // Assert
        result.Should().HaveCount(21);
        result.Should().NotContain(s => s.StartTime == bookedStart);
    }
}
