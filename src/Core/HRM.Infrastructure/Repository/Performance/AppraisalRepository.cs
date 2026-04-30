using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application.IRepository.Performance;
using HRM.Domain.Models.Entity.PerformanceModule;

namespace HRM.Infrastructure.Repository.Performance
{
    public class AppraisalRepository : IAppraisalRepository
    {
        private readonly AppDbContext _context;

        public AppraisalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Appraisal> AddAsync(Appraisal entity)
        {
            _context.Appraisals.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Appraisal?> GetByIdAsync(int Id)
        {
            return await _context.Appraisals.FindAsync(Id);
        }

        public async Task UpdateAsync(Appraisal entity)
        {
            _context.Appraisals.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}

