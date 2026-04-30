using HRM.Domain.Models.Entity.CompanyModule;
using ErrorOr;
using HRM.Application.Service;
using HRM.Domain.Common.Errors;
using MediatR;
using HRM.Application.Common.Caching;

namespace HRM.Application
{
    public class DepartmentGetDataQueryHandler : IRequestHandler<DepartmentGetDataQuery, ErrorOr<Department>>
    {
        public readonly IDepartmentRepository _departmentRepository;

        public DepartmentGetDataQueryHandler(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }
        public async Task<ErrorOr<Department>> Handle(DepartmentGetDataQuery query, CancellationToken cancellationToken)
        {
            var departments = await _departmentRepository.DepartmentGetDataAsync(query.Id);
            if (departments == null) 
            {
                return Errors.Common.DataNotFound;
            }

            return departments;
        }
    }

    public class DepartmentGetDataByCompanyIdQueryHandler : BaseHandler, IRequestHandler<DepartmentGetDataByCompanyIdQuery, ErrorOr<IEnumerable<Department>>>
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentGetDataByCompanyIdQueryHandler(IDepartmentRepository departmentRepository, IRedisCacheService cacheService) : base(cacheService)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<ErrorOr<IEnumerable<Department>>> Handle(DepartmentGetDataByCompanyIdQuery query, CancellationToken cancellationToken)
        {
            string cacheKey = CacheKeyHelper<Department>.GetAllByCompany(query.CompanyId);

            return await GetOrSetCacheAsync(
                cacheKey,
                () => _departmentRepository.DepartmentGetDataByCompanyIdAsync(query.CompanyId),
                TimeSpan.FromMinutes(10)
            );
        }
    }


    public class DepartmentGetAllDataQueryHandler : IRequestHandler<DepartmentGetAllDataQuery, ErrorOr<IEnumerable<Department>>>
        {
        public readonly IDepartmentRepository _departmentRepository;

        public DepartmentGetAllDataQueryHandler(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<ErrorOr<IEnumerable<Department>>> Handle(DepartmentGetAllDataQuery query, CancellationToken cancellationToken)
        {

            var departments = await _departmentRepository.DepartmentGetAllDataAsync();

            if (departments == null)
            {
                return Errors.Common.DataNotFound;
            }
            return ErrorOrFactory.From(departments);
        }
    }
}


