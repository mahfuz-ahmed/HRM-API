using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application.IRepository.LeaveManagement;
using Microsoft.EntityFrameworkCore;

namespace HRM.Infrastructure.Repository.LeaveManagement
{
    public class LeavePolicyRepository : ILeavePolicyRepository
    {
        private readonly AppDbContext _context;

        public LeavePolicyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LeavePolicy> AddAsync(LeavePolicy entity)
        {
            _context.LeavePolicies.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<LeavePolicy>> GetAllAsync(int tenantId)
        {
            // Note: Global query filter handles TenantId automatically
            return await _context.LeavePolicies.ToListAsync();
        }
    }
}

