// WorkSpace.Infrastructure/Services/CompanyService.cs
using System.Data;
using Dapper;
using Domain.DTOS.CompanyDTOs;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CompanyService(DateContext _db, ILogger<CompanyService> _logger) : ICompanyService
{


    public async Task<IEnumerable<Company>> GetAllAsync()
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM companies";
            _logger.LogInformation("Getting all companies");
            return await connection.QueryAsync<Company>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting all companies");
            throw;
        }
    }

    public async Task<Company?> GetByIdAsync(int id)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "SELECT * FROM companies WHERE id = @Id";
            _logger.LogInformation("Getting company with id: {Id}", id);
            return await connection.QueryFirstOrDefaultAsync<Company>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting company with id: {Id}", id);
            throw;
        }
    }

    public async Task<int> CreateAsync(CreateCompanyRequest request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = """
                INSERT INTO companies (name, phone, email, createdat)
                VALUES (@Name, @Phone, @Email, now())
                RETURNING id
                """;
            _logger.LogInformation("Creating company: {Name}", request.Name);
            return await connection.ExecuteScalarAsync<int>(sql, request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating company: {Name}", request.Name);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateCompanyRequest request)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = """
                UPDATE companies
                SET name = @Name, phone = @Phone, email = @Email
                WHERE id = @Id
                """;
            _logger.LogInformation("Updating company with id: {Id}", id);
            var affected = await connection.ExecuteAsync(sql, new
            {
                request.Name,
                request.Phone,
                request.Email,
                Id = id
            });
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating company with id: {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var connection = _db.GetDbConnection();
            var sql = "DELETE FROM companies WHERE id = @Id";
            _logger.LogInformation("Deleting company with id: {Id}", id);
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting company with id: {Id}", id);
            throw;
        }
    }
}