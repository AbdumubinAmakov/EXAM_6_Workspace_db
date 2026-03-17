// WorkSpace.Infrastructure/Services/BookingService.cs
using System.Data;
using Dapper;
using Domain.DTOS.BookingDTOs;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class BookingService(DateContext _db, ILogger<BookingService> _logger) : IBookingService
{
    public async Task<IEnumerable<Booking>> GetCompanyBookingsAsync(int companyId)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM bookings WHERE companyid = @CompanyId";
            _logger.LogInformation("Getting bookings for company id: {CompanyId}", companyId);
            return await connection.QueryAsync<Booking>(sql, new { CompanyId = companyId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting bookings for company id: {CompanyId}", companyId);
            throw;
        }
    }

    public async Task<int> CreateBookingAsync(CreateBookingRequest request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var roomSql = """
                SELECT r.priceperhour FROM rooms r
                JOIN workspaces w ON w.roomid = r.id
                WHERE w.id = @WorkspaceId
                """;
            var pricePerHour = await connection.ExecuteScalarAsync<decimal>(roomSql, new
            {
                request.WorkspaceId
            });

            var hours = (decimal)(request.EndTime - request.StartTime).TotalHours;
            var totalPrice = hours * pricePerHour;

            var sql = """
                INSERT INTO bookings 
                    (companyid, workspaceid, bookingdate, starttime, endtime, totalprice, status, createdat)
                VALUES 
                    (@CompanyId, @WorkspaceId, @BookingDate, @StartTime, @EndTime, @TotalPrice, 'pending', now())
                RETURNING id
                """;

            _logger.LogInformation("Creating booking for company id: {CompanyId}", request.CompanyId);

            // request.TotalPrice=totalPrice;
            return await connection.ExecuteScalarAsync<int>(sql, new
            {
                request.CompanyId,
                request.WorkspaceId,
                request.BookingDate,
                request.StartTime,
                request.EndTime,
                TotalPrice = totalPrice
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating booking for company id: {CompanyId}", request.CompanyId);
            throw;
        }
    }

    public async Task<bool> UpdateBookingStatusAsync(int id, UpdateBookingStatusDto request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "UPDATE bookings SET status = @Status WHERE id = @Id";
            _logger.LogInformation("Updating booking status. Id: {Id}, Status: {Status}", id, request.Status);
            var affected = await connection.ExecuteAsync(sql, new { request.Status, Id = id });
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating booking status. Id: {Id}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Booking?>> GetBookingsByDateAsync(DateTime date)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM bookings WHERE bookingdate = @Date";
            _logger.LogInformation("Getting bookings for date: {Date}", date);
            return await connection.QueryAsync<Booking>(sql, new { Date = date.Date });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting bookings for date: {Date}", date);
            throw;
        }
    }

    public async Task<BookingStatistics?> GetStatisticsAsync()
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = """
                SELECT 
                    COUNT(*) AS TotalBookings,
                    COALESCE(SUM(totalprice), 0) AS TotalRevenue,
                    COUNT(DISTINCT companyid) AS TotalCompanies
                FROM bookings
                """;
            _logger.LogInformation("Getting booking statistics");
            return await connection.QueryFirstOrDefaultAsync<BookingStatistics>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting booking statistics");
            throw;
        }
    }
}