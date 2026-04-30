using HRM.Domain.Models.Entity.Common;
namespace HRM.Domain.Models.Entity.CompanyModule;

public class Designation : Base
{
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    public required int DepartmentId { get; set; }
    public Department? Department { get; set; }
    public required string DesignationName { get; set; }
    public required string DesignationCode { get; set; }
    public bool IsActive { get; set; }
}