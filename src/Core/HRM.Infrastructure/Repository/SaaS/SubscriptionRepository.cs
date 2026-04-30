using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application.IRepository.SaaS;
using HRM.Domain.Models.Entity.SaaSModule;
using Microsoft.EntityFrameworkCore;

namespace HRM.Infrastructure.Repository.SaaS
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly AppDbContext _context;

        public SubscriptionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Subscription> AddAsync(Subscription entity)
        {
            _context.Subscriptions.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Subscription?> GetByCompanyIdAsync(int CompanyId)
        {
            return await _context.Subscriptions
                .Include(s => s.Plan)
                .ThenInclude(p => p.Features)
                .FirstOrDefaultAsync(s => s.CompanyId == CompanyId && !s.IsCanceled);
        }

        public async Task UpdateAsync(Subscription entity)
        {
            _context.Subscriptions.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Plan?> GetPlanByIdAsync(int planId)
        {
            return await _context.Plans
                .Include(p => p.Features)
                .FirstOrDefaultAsync(p => p.Id == planId);
        }
    }
}

