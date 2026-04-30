namespace Payroll.API.Models
{
    public class EmployeeDetails : BaseEntity
    {
        public int EmployeeId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public decimal BaseSalary { get; set; }
    }
}

