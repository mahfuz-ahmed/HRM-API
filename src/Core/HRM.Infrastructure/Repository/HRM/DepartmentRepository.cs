using HRM.Application;
using HRM.Domain.Models.Entity.CompanyModule;
using Microsoft.EntityFrameworkCore;

namespace HRM.Infrastructure
{
    public class DepartmentRepository(AppDbContext dbContext) : IDepartmentRepository
    {
        public async Task<Department> AddDepartmentAsync(Department department)
        {
            dbContext.Department.Add(department);
            await dbContext.SaveChangesAsync();
            return department;
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            await dbContext.SaveChangesAsync();
            return department;
        }

        public async Task<bool> DeleteDepartmentAsync(Department department)
        {
            dbContext.Department.Remove(department);
            return await dbContext.SaveChangesAsync() > 0;

        }

        public async Task<Department> DepartmentGetDataAsync(int Id)
        {
            return await dbContext.Department.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<Department>> DepartmentGetDataByCompanyIdAsync(int CompanyId)
        {
            return await dbContext.Department
                .Where(x => x.CompanyId == CompanyId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Department>> DepartmentGetAllDataAsync()
        {
            return await dbContext.Department.ToListAsync();

            //var data = await dbContext.Department
            //.IgnoreQueryFilters()
            //.ToListAsync();
            //return data;
        }

        public async Task<bool> IsDepartmentExistAsync(string departmentName, int CompanyId)
        {
            return await dbContext.Department
                .AnyAsync(x => x.DepartmentName == departmentName && x.CompanyId == CompanyId);
        }

        public async Task<bool> IsDepartmentInUseAsync(int DepartmentId)
        {
            if (await dbContext.UserDetails.AnyAsync(e => e.DepartmentId == DepartmentId))
                return true;

            if (await dbContext.Designation.AnyAsync(e => e.DepartmentId == DepartmentId))
                return true;

            return false;
        }
    }
}

