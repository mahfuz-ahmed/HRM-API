using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.CompanyModule;

public class Department : Base
{
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    public required string DepartmentCode { get; set; }
    public required string DepartmentName { get; set; }
    public bool IsActive { get; set; }
}