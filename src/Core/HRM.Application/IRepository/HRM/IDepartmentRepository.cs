using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Application
{
    public interface IDepartmentRepository
    {
        Task<Department> AddDepartmentAsync(Department department);
        Task<Department> UpdateDepartmentAsync(Department department);
        Task<bool> DeleteDepartmentAsync(Department department);
        Task<Department> DepartmentGetDataAsync(int Id);
        Task<IEnumerable<Department>> DepartmentGetDataByCompanyIdAsync(int CompanyId);
        Task<IEnumerable<Department>> DepartmentGetAllDataAsync();
        Task<bool> IsDepartmentExistAsync(string departmentName, int CompanyId);
        Task<bool> IsDepartmentInUseAsync(int DepartmentId);
    }
}

