using HRM.Application.Common.Interfaces;
using HRM.Application.DTO;
using HRM.Domain.Authentication;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Saga;
using System.Reflection;
namespace HRM.Infrastructure
{
    public class AppDbContext : DbContext
    {
        private readonly ITenantProvider _tenantProvider;

        public AppDbContext(DbContextOptions options, ITenantProvider tenantProvider) : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<UserDetails> UserDetails { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Holidays> Holidays { get; set; }
        public DbSet<Designation> Designation { get; set; }
        public DbSet<Policies> Policies { get; set; }
        public DbSet<EducationHistory> EducationHistory { get; set; }
        public DbSet<AttendanceStatus> AttendanceStatus { get; set; }
        public DbSet<LeaveType> LeaveType { get; set; }
        public DbSet<Leave> Leave { get; set; }
        public DbSet<LeavePolicy> LeavePolicies { get; set; }
        public DbSet<LeaveBalance> LeaveBalances { get; set; }
        public DbSet<LeaveEncashment> LeaveEncashments { get; set; }
        public DbSet<BankInformation> BankInformation { get; set; }
        public DbSet<PaySlip> PaySlip { get; set; }
        public DbSet<RequestStatus> Status { get; set; }
        public DbSet<UserAttendance> UserAttendance { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }
        public DbSet<AttendanceBreaks> AttendanceBreaks { get; set; }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }
        public DbSet<WorkHistory> WorkHistories { get; set; }
        public DbSet<EmployeeDocument> EmployeeDocuments { get; set; }

        public DbSet<JobPosting> JobPostings { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Interview> Interviews { get; set; }

        public DbSet<KPI> KPIs { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Appraisal> Appraisals { get; set; }
        public DbSet<Feedback360> Feedback360s { get; set; }

        public DbSet<WorkflowTemplate> WorkflowTemplates { get; set; }
        public DbSet<WorkflowStep> WorkflowSteps { get; set; }
        public DbSet<WorkflowInstance> WorkflowInstances { get; set; }
        public DbSet<WorkflowAction> WorkflowActions { get; set; }

        public DbSet<Plan> Plans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<FeatureAccess> FeatureAccesses { get; set; }

        public DbSet<AttendanceDto> AttendanceDtos { get; set; } = null!;
        public DbSet<AttendanceSummaryDto> AttendanceSummaryDtos { get; set; } = null!;
        public DbSet<OnboardingSagaState> OnboardingSagaStates { get; set; } = null!;


        // Configure model: apply global tenant filtering, disable cascade delete, and setup keyless DTOs & saga state

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AttendanceDto>().HasNoKey();
            modelBuilder.Entity<AttendanceSummaryDto>().HasNoKey();

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(Base).IsAssignableFrom(entityType.ClrType) &&
                    entityType.ClrType != typeof(Tenant) &&
                    entityType.ClrType != typeof(Company) &&
                    entityType.ClrType != typeof(Plan) &&
                    entityType.ClrType != typeof(Subscription))
                {
                    var method = typeof(AppDbContext)
                        .GetMethod(nameof(SetTenantFilter), BindingFlags.NonPublic | BindingFlags.Instance)
                        ?.MakeGenericMethod(entityType.ClrType);

                    method?.Invoke(this, new object[] { modelBuilder });
                }
            }

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.NoAction;
            }

            modelBuilder.Entity<OnboardingSagaState>(entity =>
            {
                entity.HasKey(x => x.CorrelationId);
                entity.Property(x => x.CurrentState).HasMaxLength(64);
            });
        }


        // Multi-tenant data isolation: only current tenant data will be returned
        private void SetTenantFilter<T>(ModelBuilder modelBuilder) where T : Base
        {
            modelBuilder.Entity<T>().HasQueryFilter(e =>
                _tenantProvider.TenantId == Guid.Empty ||
                e.TenantId == _tenantProvider.TenantId
            );
        }

        // Apply global audit fields and multi-tenant data assignment before saving changes
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<Base>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Property("Id").IsModified = false;
                }
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;

                    if (_tenantProvider.TenantId != Guid.Empty)
                        entry.Entity.TenantId = _tenantProvider.TenantId;

                    if (_tenantProvider.UserId != 0)
                        entry.Entity.CreatedBy = _tenantProvider.UserId;

                    var companyProp = entry.Metadata.FindProperty("CompanyId");
                    if (companyProp != null && _tenantProvider.CompanyId != 0)
                    {
                        entry.Property("CompanyId").CurrentValue = _tenantProvider.CompanyId;
                    }
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;

                    if (_tenantProvider.UserId != 0)
                        entry.Entity.UpdatedBy = _tenantProvider.UserId;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}