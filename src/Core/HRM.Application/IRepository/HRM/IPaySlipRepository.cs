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
using HRM.Domain;

namespace HRM.Application
{
    public interface IPaySlipRepository
    {
        Task<PaySlip> AddPaySlipAsync(PaySlip paySlip);  
        Task<PaySlip> UpdatePaySlipAsync(int paySlipId, PaySlip paySlip);
        Task<bool> DeletePaySlipAsync(int paySlipId);
        Task<PaySlip> PaySlipGetDataAsync(int Id);
        //Task<List<PaySlip>> GetPaySlipByName(string name);
        Task<IEnumerable<PaySlip>> PaySlipGetAllDataAsync();
    }
}

