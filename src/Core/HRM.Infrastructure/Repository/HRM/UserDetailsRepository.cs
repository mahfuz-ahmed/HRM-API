using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application;
using HRM.Domain.Models.Entity.EmployeeModule;
using Microsoft.EntityFrameworkCore;


namespace HRM.Infrastructure
{
    public class UserDetailsRepository(AppDbContext dbContext) : IUserDetailsRepository
    {
        public async Task<UserDetails> AddUserDetailsAsync(UserDetails userDetails)
        {
            dbContext.UserDetails.Add(userDetails);
            await dbContext.SaveChangesAsync();
            return userDetails;
        }

        public async Task<UserDetails> UpdateUserDetailsAsync(int Id, UserDetails userDetails)
        {
            //var updateUserDetails = await dbContext.UserDetails.FirstOrDefaultAsync(x => x.Id == Id);
            //if (updateUserDetails is not null)
            //{
            //    updateUserDetails.UserId = userDetails.UserId;
            //    updateUserDetails.FirstName = userDetails.FirstName;
            //    updateUserDetails.LastName = userDetails.LastName;
            //    updateUserDetails.Gender = userDetails.Gender;
            //    updateUserDetails.BirthDate = userDetails.BirthDate;
            //    updateUserDetails.NIDNumber = userDetails.NIDNumber;
            //    updateUserDetails.DepartmentId = userDetails.DepartmentId;
            //    updateUserDetails.DesignationId = userDetails.DesignationId;
            //    updateUserDetails.PresentAddress = userDetails.PresentAddress;
            //    updateUserDetails.PermanentAddress = userDetails.PermanentAddress;
            //    updateUserDetails.Image = userDetails.Image;
            //    updateUserDetails.About = userDetails.About;
            //    updateUserDetails.Signature = userDetails.Signature;
            //    updateUserDetails.EntryUserID = userDetails.EntryUserID;
            //    updateUserDetails.EntryDate = userDetails.EntryDate;
            //    updateUserDetails.UpdateUserId = userDetails.UpdateUserId;
            //    updateUserDetails.UpdateDate = userDetails.UpdateDate;
            //    await dbContext.SaveChangesAsync();
            //    return updateUserDetails;
            //}
            //return updateUserDetails;

            await dbContext.SaveChangesAsync();
            return userDetails;
        }

        public async Task<bool> DeleteUserDetailsAsync(int Id)
        {
            var deleteUserDetails = await dbContext.UserDetails.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteUserDetails is not null)
            {
                dbContext.UserDetails.Remove(deleteUserDetails);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<UserDetails?> UserDetailsGetDataAsync(int Id)
        {
            return await dbContext.UserDetails.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<UserDetails?> UserDetailsGetDataByUserIDAsync(int UserId)
        {

            return await dbContext.UserDetails
                .FirstOrDefaultAsync(x => x.UserId == UserId);
        }

        public async Task<IEnumerable<UserDetails>> UserDetailsGetAllDataAsync()
        {
            return await dbContext.UserDetails.ToListAsync();
        }
    }
}

