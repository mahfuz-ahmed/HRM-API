using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Application.IRepository.Workflow;
using HRM.Domain.Models.Entity.WorkflowModule;
using Microsoft.EntityFrameworkCore;

namespace HRM.Infrastructure.Repository.Workflow
{
    public class WorkflowRepository : IWorkflowRepository
    {
        private readonly AppDbContext _context;

        public WorkflowRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<WorkflowTemplate?> GetTemplateAsync(int Id)
        {
            return await _context.WorkflowTemplates
                .Include(t => t.Steps)
                .FirstOrDefaultAsync(t => t.Id == Id);
        }
        
        public async Task<WorkflowTemplate?> GetTemplateByNameAsync(string name)
        {
            return await _context.WorkflowTemplates
                .Include(t => t.Steps)
                .FirstOrDefaultAsync(t => t.Name == name);
        }

        public async Task<WorkflowInstance> CreateInstanceAsync(WorkflowInstance instance)
        {
            _context.WorkflowInstances.Add(instance);
            await _context.SaveChangesAsync();
            return instance;
        }

        public async Task<WorkflowInstance?> GetInstanceAsync(int Id)
        {
            return await _context.WorkflowInstances
                .Include(i => i.Actions)
                .FirstOrDefaultAsync(i => i.Id == Id);
        }

        public async Task AddActionAsync(WorkflowAction action)
        {
            _context.WorkflowActions.Add(action);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateInstanceAsync(WorkflowInstance instance)
        {
            _context.WorkflowInstances.Update(instance);
            await _context.SaveChangesAsync();
        }
    }
}

