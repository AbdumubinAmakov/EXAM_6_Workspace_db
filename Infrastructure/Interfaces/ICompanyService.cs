using System;
using Domain.DTOS.CompanyDTOs;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICompanyService
{
    Task<IEnumerable<Company>> GetAllAsync();
    Task<Company?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateCompanyRequest request);
    Task<bool> UpdateAsync(int id, UpdateCompanyRequest request);
    Task<bool> DeleteAsync(int id);
}
