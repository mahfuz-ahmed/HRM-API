using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application;
using HRM.Application.DTO;
using HRM.Domain.Models.Entity.AttendanceModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace HRM.Infrastructure
{
    public class UserAttendanceRepository(AppDbContext dbContext) : IUserAttendanceRepository
    {
        public async Task<UserAttendance> AddUserAttendanceAsync(UserAttendance userAttendance)
        {
            dbContext.UserAttendance.Add(userAttendance);
            await dbContext.SaveChangesAsync();
            return userAttendance;
        }

        public async Task<UserAttendance> UpdateUserAttendanceAsync(int Id, UserAttendance userAttendance)
        {
            var updateUserAttendance = await dbContext.UserAttendance.FirstOrDefaultAsync(x => x.Id == Id);
            if (updateUserAttendance is not null)
            {
                updateUserAttendance.UserId = userAttendance.UserId;
                updateUserAttendance.AttendanceStatusId = userAttendance.AttendanceStatusId;
                updateUserAttendance.AttendanceDate = userAttendance.AttendanceDate;
                updateUserAttendance.CheckIn = userAttendance.CheckIn;
                updateUserAttendance.CheckOut = userAttendance.CheckOut;
                updateUserAttendance.Late = userAttendance.Late;
                updateUserAttendance.ProductionHours = userAttendance.ProductionHours;
                updateUserAttendance.IsAdmin = userAttendance.IsAdmin;
                updateUserAttendance.CreatedBy = userAttendance.CreatedBy;
                updateUserAttendance.CreatedAt = userAttendance.CreatedAt;
                updateUserAttendance.UpdatedBy = userAttendance.UpdatedBy;
                updateUserAttendance.UpdatedAt = userAttendance.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updateUserAttendance;
            }
            return userAttendance;
        }

        public async Task<bool> DeleteUserAttendanceAsync(int Id)
        {
            var deleteUserAttendance = await dbContext.UserAttendance.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteUserAttendance is not null)
            {
                dbContext.UserAttendance.Remove(deleteUserAttendance);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<UserAttendance> UserAttendanceGetDataAsync(int Id)
        {
            return await dbContext.UserAttendance.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<UserAttendance>> UserAttendanceGetAllDataAsync()
        {

            try
            {
                return await dbContext.UserAttendance.ToListAsync();

            }
            catch (Exception)
            {

                throw;
            }

        }
        public async Task<IEnumerable<AttendanceDto>> UserAttendanceGetDataByDateAsync(
            int CompanyId, string? startDate, string? endDate)
        {
            try
            {
                // Create parameters
                var companyParam = new SqlParameter("@CompanyId", CompanyId);
                var startParam = new SqlParameter("@StartDate", string.IsNullOrEmpty(startDate) ? DBNull.Value :
                    DateTime.TryParse(startDate, out var start) ? start : throw new ArgumentException("Invalid start date"));
                var endParam = new SqlParameter("@EndDate", string.IsNullOrEmpty(endDate) ? DBNull.Value :
                    DateTime.TryParse(endDate, out var end) ? end : throw new ArgumentException("Invalid end date"));

                // Call stored procedure
                var attendances = await dbContext.AttendanceDtos
                    .FromSqlRaw("EXEC sp_GetAttendanceDetails @CompanyId, @StartDate, @EndDate",
                                companyParam, startParam, endParam)
                    .ToListAsync();

                return attendances;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<UserAttendance> UserAttendanceCheckInAsync(UserAttendance userAttendance)
        {
            dbContext.UserAttendance.Add(userAttendance);
            await dbContext.SaveChangesAsync();
            return userAttendance;
        }

        public Task<UserAttendance> UserAttendanceCheckOutAsync(UserAttendance userAttendance)
        {
            throw new NotImplementedException();
        }

        public async Task<AttendanceSummaryDto> UserAttendanceGetSummaryAsync(int CompanyId, string? startDate, string? endDate)
        {
            try
            {
                // Create parameters
                var companyParam = new SqlParameter("@CompanyId", CompanyId);
                var startParam = new SqlParameter("@StartDate", string.IsNullOrEmpty(startDate) ? DBNull.Value :
                    DateTime.TryParse(startDate, out var start) ? start : throw new ArgumentException("Invalid start date"));
                var endParam = new SqlParameter("@EndDate", string.IsNullOrEmpty(endDate) ? DBNull.Value :
                    DateTime.TryParse(endDate, out var end) ? end : throw new ArgumentException("Invalid end date"));

                // Call stored procedure
                var summaries = await dbContext.AttendanceSummaryDtos
                    .FromSqlRaw("EXEC sp_GetAttendanceSummary @CompanyId, @StartDate, @EndDate",
                                companyParam, startParam, endParam)
                    .ToListAsync();

                var summary = summaries.FirstOrDefault();

                return summary;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

