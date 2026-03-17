// WorkSpace.Infrastructure/Services/WorkspaceService.cs
using System.Data;
using Dapper;
using Domain.DTOS.WorkspaceDTOs;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class WorkspaceService(DateContext _db, ILogger<WorkspaceService> _logger) : IWorkspaceService
{
    public async Task<IEnumerable<Workspace>> GetAllAsync()
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM workspaces";
            _logger.LogInformation("Getting all workspaces");
            return await connection.QueryAsync<Workspace>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting all workspaces");
            throw;
        }
    }

    public async Task<Workspace?> GetByIdAsync(int id)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM workspaces WHERE id = @Id";
            _logger.LogInformation("Getting workspace with id: {Id}", id);
            return await connection.QueryFirstOrDefaultAsync<Workspace>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting workspace with id: {Id}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Workspace>> GetByRoomAsync(int roomId)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM workspaces WHERE roomid = @RoomId";
            _logger.LogInformation("Getting workspaces by room id: {RoomId}", roomId);
            return await connection.QueryAsync<Workspace>(sql, new { RoomId = roomId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting workspaces by room id: {RoomId}", roomId);
            throw;
        }
    }

    public async Task<int> CreateAsync(CreateWorkspaceRequest request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = """
                INSERT INTO workspaces (room_id, name, type, createdat)
                VALUES (@RoomId, @Name, @Type, now())
                RETURNING id
                """;
            _logger.LogInformation("Creating workspace: {Name}", request.Name);
            return await connection.ExecuteScalarAsync<int>(sql, request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating workspace: {Name}", request.Name);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateWorkspaceRequest request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = """
                UPDATE workspaces
                SET room_id = @RoomId, name = @Name, type = @Type
                WHERE id = @Id
                """;
            _logger.LogInformation("Updating workspace with id: {Id}", id);
            var affected = await connection.ExecuteAsync(sql, new
            {
                request.RoomId,
                request.Name,
                request.Type,
                Id = id
            });
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating workspace with id: {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "DELETE FROM workspaces WHERE id = @Id";
            _logger.LogInformation("Deleting workspace with id: {Id}", id);
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting workspace with id: {Id}", id);
            throw;
        }
    }
}