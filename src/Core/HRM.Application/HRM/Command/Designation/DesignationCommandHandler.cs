using HRM.Domain.Models.Entity.CompanyModule;
using ErrorOr;
using HRM.Application.Service;
using MediatR;
using HRM.Domain.Common.Errors;
using AutoMapper;
using HRM.Application.IRepository.Authentication;
using HRM.Application.Common.Interfaces;


namespace HRM.Application
{
    public class AddDesignationCommandHandler : IRequestHandler<AddDesignationCommand, ErrorOr<Designation>>
    {
        private readonly IDesignationRepository _designationRepository;
        private readonly IRedisCacheService _cacheService;


        public AddDesignationCommandHandler(IDesignationRepository designationRepository, IRedisCacheService cacheService)
        {
            _designationRepository = designationRepository;
            _cacheService = cacheService;
        }

        public async Task<ErrorOr<Designation>> Handle(AddDesignationCommand command, CancellationToken cancellationToken)
        {

            bool isExist = await _designationRepository.IsDesignationExistAsync(command.designation.DesignationName, command.designation.CompanyId);
            if (isExist)
            {
                return Errors.Common.Exist;
            }

            var addedDesignation = await _designationRepository.AddDesignationAsync(command.designation);

            // Invalidate cache after insert
            string cacheKey = CacheKeyHelper<Designation>.GetAllByCompany(command.designation.CompanyId);
            await _cacheService.RemoveAsync(cacheKey);

            return addedDesignation;
        }
    }

    public class UpdateDesignationCommandHandler : IRequestHandler<UpdateDesignationCommand, ErrorOr<Designation>>
    {
        private readonly IDesignationRepository _designationRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IMapper _mapper;

        public UpdateDesignationCommandHandler(IDesignationRepository designationRepository, IRedisCacheService cacheService, IMapper mapper)
        {
            _designationRepository = designationRepository;
            _cacheService = cacheService;
            _mapper = mapper;
        }

        public async Task<ErrorOr<Designation>> Handle(UpdateDesignationCommand command, CancellationToken cancellationToken)
        {

            var existingDesignation = await _designationRepository.DesignationGetDataAsync(command.DesignationId);

            if (existingDesignation is null)
                return Errors.Common.DataNotFound;

            // Map updated fields onto existing entity
            _mapper.Map(command.designation, existingDesignation);

            var upadeteddesignation = await _designationRepository.UpdateDesignationAsync(command.DesignationId, command.designation);

            // Invalidate cache after insert
            string cacheKey = CacheKeyHelper<Designation>.GetAllByCompany(command.designation.CompanyId);
            await _cacheService.RemoveAsync(cacheKey);

            return upadeteddesignation;
        }
    }

    public class DeleteDesignationCommandHandler : IRequestHandler<DeleteDesignationCommand, ErrorOr<bool>>
    {
        private readonly IDesignationRepository _designationRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ITokenUser _tokenUser;
        private readonly ITenantProvider _tenantProvider;

        public DeleteDesignationCommandHandler(IDesignationRepository designationRepository, IRedisCacheService cacheService, ITokenUser tokenUser,ITenantProvider tenantProvider)
        {
            _designationRepository = designationRepository;
            _cacheService = cacheService;
            _tokenUser = tokenUser;
            _tenantProvider = tenantProvider;  
        }
        public async Task<ErrorOr<bool>> Handle(DeleteDesignationCommand command, CancellationToken cancellationToken)
        {

            //int CompanyId = int.Parse(_tokenUser.GetUserCompanyId());

            int CompanyId = _tenantProvider.CompanyId;

            var designation = await _designationRepository.DesignationGetDataAsync(command.DesignationId);

            if (designation == null)
            {
                return Errors.Common.DataNotFound;
            }

            bool isInUse = await _designationRepository.IsDesignationInUseAsync(command.DesignationId);
            if (isInUse)
            {
                return Errors.Common.IsUsed("Designation");
            }

            // Invalidate cache after insert
            string cacheKey = CacheKeyHelper<Designation>.GetAllByCompany(CompanyId);
            await _cacheService.RemoveAsync(cacheKey);

            return await _designationRepository.DeleteDesignationAsync(designation);
        }
    }
}

