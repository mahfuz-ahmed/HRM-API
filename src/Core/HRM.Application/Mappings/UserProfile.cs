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
using AutoMapper;
using HRM.Application;
using HRM.Domain;

namespace HRM.Application
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            //CreateMap<User, QueryUserDto>();

            //CreateMap<CommandUserDto, User>();

            //CreateMap<CommandUserDetailsDto, UserDetails>();


            // User ? CommandUserDto
            CreateMap<Users, CommandUserDto>()
                .ReverseMap();

            // UserDetails <-> CommandUserDetailsDto
            CreateMap<CommandUserDetailsDto, UserDetails>()
                .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId > 0 ? src.DepartmentId : null))
                .ForMember(dest => dest.DesignationId, opt => opt.MapFrom(src => src.DesignationId > 0 ? src.DesignationId : null))
                .ReverseMap();

            // User ? QueryUserDto
            CreateMap<Users, QueryUserDto>()
                .ReverseMap();


            // User mapping (nested inside Company)
            //CreateMap<CommandUserDto, User>()
            //.ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(_ => DateTime.UtcNow));

            //CreateMap<CommandUserDetailsDto, UserDetails>()
            //    .ForMember(dest => dest.Id, opt => opt.Ignore());

        }
    }
}

