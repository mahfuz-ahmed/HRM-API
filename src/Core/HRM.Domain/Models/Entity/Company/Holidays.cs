using HRM.Domain.Models.Entity.Common;
namespace HRM.Domain.Models.Entity.CompanyModule;

public class Holidays : Base
{
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    public required string HolidayName { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public DateTime Date { get; set; }
    public bool IsActive { get; set; }
}