using HRM.Domain.Models.Entity.Common;
namespace HRM.Domain.Models.Entity.CompanyModule;

public class Company : Base
{
    public required string Email { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public int Phone { get; set; }
    public int Fax { get; set; }
    public required string Web { get; set; }
    public required string Logo { get; set; }
}