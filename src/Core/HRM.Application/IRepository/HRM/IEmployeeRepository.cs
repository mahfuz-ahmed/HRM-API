using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Application
{
    public interface IUserRepository
    {
        Task<Users> AddUserAsync(Users user);
        Task SignUpAsync(Company company, Users user);
        Task<Users> UpdateUserAsync(Users existingUser);
        Task<bool> DeleteUserAsync(Users user);
        Task<Users> UserGetDataAsync(int Id);
        Task<Users> UserGetDataByEmailAsync(string email);
        Task<IEnumerable<Users>> UserGetDataByCompanyID(int CompanyId);
        Task<IEnumerable<Users>> UserGetAllDataAsync();
    }
}

