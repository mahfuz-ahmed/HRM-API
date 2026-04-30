using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application.IRepository.ATS;
using HRM.Domain.Models.Entity.ATSModule;

namespace HRM.Infrastructure.Repository.ATS
{
    public class JobPostingRepository : IJobPostingRepository
    {
        private readonly AppDbContext _context;

        public JobPostingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<JobPosting> AddAsync(JobPosting entity)
        {
            _context.JobPostings.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}

