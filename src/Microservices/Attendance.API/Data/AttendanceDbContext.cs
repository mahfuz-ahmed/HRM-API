using Attendance.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Attendance.API.Data
{
    public class AttendanceDbContext : DbContext
    {
        public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options)
            : base(options)
        {
        }

        public DbSet<EmployeeDetails> Employees { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<LatePolicy> LatePolicies { get; set; }
        public DbSet<OvertimeRule> OvertimeRules { get; set; }
        public DbSet<BiometricLog> BiometricLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Note: Since this is a Microservice, we also need multi-tenancy here.
            // Ideally we pass an ITenantProvider just like the monolith, but for MVP
            // we will set up the tables first.
        }
    }
}

