using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.CompanyModule;

public class Branch : Base
{
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
}