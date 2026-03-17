// WorkSpace.Infrastructure/Services/RoomService.cs
using System.Data;
using Dapper;
using Domain.DTOS.RoomDTOs;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RoomService(DateContext _db, ILogger<RoomService> _logger) : IRoomService
{
    public async Task<IEnumerable<Room>> GetAllAsync()
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM rooms";
            _logger.LogInformation("Getting all rooms");
            return await connection.QueryAsync<Room>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting all rooms");
            throw;
        }
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM rooms WHERE id = @Id";
            _logger.LogInformation("Getting room with id: {Id}", id);
            return await connection.QueryFirstOrDefaultAsync<Room>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting room with id: {Id}", id);
            throw;
        }
    }

    public async Task<int> CreateAsync(RoomCreateDto request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = """
                INSERT INTO rooms (name, capacity, priceperhour, createdat)
                VALUES (@Name, @Capacity, @PricePerHour, now())
                RETURNING id
                """;
            _logger.LogInformation("Creating room: {Name}", request.Name);
            return await connection.ExecuteScalarAsync<int>(sql, request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating room: {Name}", request.Name);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, RoomUpdateDto request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = """
                UPDATE rooms
                SET name = @Name, capacity = @Capacity, priceperhour = @PricePerHour
                WHERE id = @Id
                """;
            _logger.LogInformation("Updating room with id: {Id}", id);
            var affected = await connection.ExecuteAsync(sql, new
            {
                request.Name,
                request.Capacity,
                request.PricePerHour,
                Id = id
            });
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating room with id: {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "DELETE FROM rooms WHERE id = @Id";
            _logger.LogInformation("Deleting room with id: {Id}", id);
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting room with id: {Id}", id);
            throw;
        }
    }
}