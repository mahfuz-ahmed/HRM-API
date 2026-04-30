using AutoMapper;
using ErrorOr;
using HRM.Application.Common.Interfaces;
using HRM.Application.IRepository.Authentication;
using HRM.Application.Service;
using HRM.Domain.Common.Errors;
using HRM.Domain.Models.Entity.CompanyModule;
using MediatR;

namespace HRM.Application
{
    public class AddDepartmentCommandHandler : IRequestHandler<AddDepartmentCommand, ErrorOr<Department>>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ITenantProvider _tenantProvider;

        public AddDepartmentCommandHandler(IDepartmentRepository departmentRepository, IRedisCacheService cacheService, ITenantProvider tenantProvider)
        {
            _departmentRepository = departmentRepository;
            _cacheService = cacheService;
            _tenantProvider = tenantProvider;
        }
        public async Task<ErrorOr<Department>> Handle(AddDepartmentCommand command, CancellationToken cancellationToken)
        {
            int companyId = _tenantProvider.CompanyId;
            bool isExist = await _departmentRepository.IsDepartmentExistAsync(command.department.DepartmentName, companyId);
            if (isExist)
            {
               return Errors.Common.Exist;
            }
            var addedDepartment = await _departmentRepository.AddDepartmentAsync(command.department);
            // Invalidate cache after insert
            string cacheKey = CacheKeyHelper<Department>.GetAllByCompany(companyId);
            await _cacheService.RemoveAsync(cacheKey);

            return addedDepartment;
        }
    }

    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, ErrorOr<Department>>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ITenantProvider _tenantProvider;
        private readonly IMapper _mapper;

        public UpdateDepartmentCommandHandler(IDepartmentRepository departmentRepository, IRedisCacheService redisCache,IMapper mapper, ITenantProvider tenantProvider)
        {
            _departmentRepository = departmentRepository;
            _cacheService = redisCache;
            _mapper = mapper;
            _tenantProvider = tenantProvider;
        }

        public async Task<ErrorOr<Department>> Handle(UpdateDepartmentCommand command, CancellationToken cancellationToken)
        {
            int companyId = _tenantProvider.CompanyId;

            var existingDepartment = await _departmentRepository.DepartmentGetDataAsync(command.DepartmentId);

            if (existingDepartment is null)
                return Errors.Common.DataNotFound;

            existingDepartment.DepartmentCode = command.department.DepartmentCode;
            existingDepartment.DepartmentName = command.department.DepartmentName;
            existingDepartment.IsActive = command.department.IsActive;

            // Map updated fields onto existing entity
            //_mapper.Map(command.department, existingDepartment);

            var department = await _departmentRepository.UpdateDepartmentAsync(existingDepartment);

            // Invalidate cache
            //string cacheKey = CacheKeyHelper<Department>.GetAllByCompany(command.department.CompanyId);
            string cacheKey = CacheKeyHelper<Department>.GetAllByCompany(companyId);
            await _cacheService.RemoveAsync(cacheKey);
            return department;
        }
    }

    public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, ErrorOr<bool>>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ITokenUser _tokenUser;

        public DeleteDepartmentCommandHandler(IDepartmentRepository departmentRepository, IRedisCacheService cacheService,ITokenUser tokenUser)
        {
            _departmentRepository = departmentRepository;
            _cacheService = cacheService;
            _tokenUser = tokenUser;
        }
        public async Task<ErrorOr<bool>> Handle(DeleteDepartmentCommand command, CancellationToken cancellationToken)
        {

            int CompanyId = int.Parse(_tokenUser.GetUserCompanyId());

            var department = await _departmentRepository.DepartmentGetDataAsync(command.DepartmentId);

            if (department == null)
            {
                return Errors.Common.DataNotFound;
            }

            bool isInUse = await _departmentRepository.IsDepartmentInUseAsync(command.DepartmentId);
            if (isInUse) 
            {
                return Errors.Common.IsUsed("Department");
            }

            // Invalidate cache after insert
            string cacheKey = CacheKeyHelper<Department>.GetAllByCompany(CompanyId);
            await _cacheService.RemoveAsync(cacheKey);

            return await _departmentRepository.DeleteDepartmentAsync(department);
        }
    }
}

