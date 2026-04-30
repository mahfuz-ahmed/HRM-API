using Microsoft.EntityFrameworkCore;
using Payroll.API.Models;

namespace Payroll.API.Data
{
    public class PayrollDbContext : DbContext
    {
        public PayrollDbContext(DbContextOptions<PayrollDbContext> options) : base(options)
        {
        }

        public DbSet<SalaryStructure> SalaryStructures { get; set; }
        public DbSet<SalaryComponent> SalaryComponents { get; set; }
        public DbSet<Payslip> Payslips { get; set; }
        public DbSet<EmployeeDetails> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Global Query filters for TenantId can be added here
        }
    }
}

