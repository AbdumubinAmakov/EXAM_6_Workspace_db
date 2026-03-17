using System;

namespace Domain.DTOS.CompanyDTOs;

public class UpdateCompanyRequest
{    
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
