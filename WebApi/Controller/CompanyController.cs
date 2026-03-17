using Domain.DTOS.CompanyDTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/companies")]
public class CompanyController(ICompanyService _companyService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Company>> GetAllAsync()
    {
        return await _companyService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Company?> GetByIdAsync(int id)
    {
        return await _companyService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<int> CreateAsync(CreateCompanyRequest request)
    {
        return await _companyService.CreateAsync(request);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, UpdateCompanyRequest request)
    { return await _companyService.UpdateAsync(id, request); }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _companyService.DeleteAsync(id);
    }
}