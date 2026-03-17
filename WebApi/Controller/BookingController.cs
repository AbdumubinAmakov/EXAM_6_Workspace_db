using Domain.DTOS.BookingDTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingController(IBookingService _bookingService) : ControllerBase
{
    [HttpGet("company/{companyId:int}")]
    public async Task<IEnumerable<Booking>> GetCompanyBookingsAsync(int companyId)
    {
        return await _bookingService.GetCompanyBookingsAsync(companyId);
    }

    [HttpPost]
    public async Task<int> CreateAsync(CreateBookingRequest request)
    {
        return await _bookingService.CreateBookingAsync(request);
    }

    [HttpPut("{id:int}/status")]
    public async Task<bool> UpdateStatusAsync(int id, UpdateBookingStatusDto request)
    {
        return await _bookingService.UpdateBookingStatusAsync(id, request);
    }

    [HttpGet("daily")]
    public async Task<IEnumerable<Booking?>> GetByDateAsync([FromQuery] DateTime date)
    {
        return await _bookingService.GetBookingsByDateAsync(date);
    }

    [HttpGet("statistics")]
    public async Task<BookingStatistics?> GetStatisticsAsync()
    {
        return await _bookingService.GetStatisticsAsync();
    }
}