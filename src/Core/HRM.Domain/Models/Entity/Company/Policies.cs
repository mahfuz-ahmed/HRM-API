using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.CompanyModule;

public class Policies : Base
{
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    public required int DepartmentId { get; set; }
    public Department? Department { get; set; }
    public required string Description { get; set; }
    public required DateTime CreatedDate { get; set; }
}