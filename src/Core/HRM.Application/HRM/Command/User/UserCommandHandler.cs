using HRM.Domain.Models.Entity.EmployeeModule;
using AutoMapper;
using ErrorOr;
using HRM.Application.Service;
using HRM.Application.Common.Exceptions;
using HRM.Application.IRepository.Authentication;
using HRM.Domain.Common.Errors;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using MassTransit;

namespace HRM.Application
{
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, ErrorOr<Users>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<Users> _passwordHasher;
        private readonly IRedisCacheService _cacheService;
        private readonly IMapper _mapper;
        private readonly ITokenUser _tokenUser;
        private readonly IWebHostEnvironment _env;
        private readonly IPublishEndpoint _publishEndpoint;

        public AddUserCommandHandler(IUserRepository userRepository, IPasswordHasher<Users> passwordHasher,IRedisCacheService redisCacheService, IMapper mapper,ITokenUser tokenUser, IWebHostEnvironment env, IPublishEndpoint publishEndpoint)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _cacheService = redisCacheService;
            _mapper = mapper;
            _tokenUser = tokenUser;
            _env = env;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<ErrorOr<Users>> Handle(AddUserCommand command, CancellationToken cancellationToken)
        {

            int CompanyId = int.Parse(_tokenUser.GetUserCompanyId());

            if (command.image != null)
            {


                var imageDir = Path.Combine(_env.WebRootPath, "Uploads", "Images",  command.user.Id.ToString());
                if (!Directory.Exists(imageDir)) Directory.CreateDirectory(imageDir);

                var uniqueImageName = $"{Guid.NewGuid()}_{command.image.FileName}";
                var imagePath = Path.Combine(imageDir, uniqueImageName);

                using var imageStream = new FileStream(imagePath, FileMode.Create);
                await command.image.CopyToAsync(imageStream);

                // Save relative path in DB
                command.user.userDetails.Image = Path.Combine("Uploads", "Images", command.user.Id.ToString(), uniqueImageName).Replace("\\", "/");

            }

            if (command.signature != null)
            {
                var sigDir = Path.Combine(_env.WebRootPath, "Uploads", "Signatures", command.user.Id.ToString());
                if (!Directory.Exists(sigDir)) Directory.CreateDirectory(sigDir);

                var uniqueSigName = $"{Guid.NewGuid()}_{command.signature.FileName}";
                var sigPath = Path.Combine(sigDir, uniqueSigName);

                using var sigStream = new FileStream(sigPath, FileMode.Create);
                await command.signature.CopyToAsync(sigStream);

                command.user.userDetails.Signature = Path.Combine("Uploads", "Signatures", command.user.Id.ToString(), uniqueSigName).Replace("\\", "/");
            }

            var exist = await _userRepository.UserGetDataByEmailAsync(command.user.Email);

            if (exist != null)
            {
                throw new AlreadyExist("Email already exist");
            }

            command.user.Password = _passwordHasher.HashPassword(command.user, command.user.Password);

            var addedUser = await _userRepository.AddUserAsync(command.user);

            // Invalidate cache after insert
            string cacheKey = CacheKeyHelper<Users>.GetAllByCompany(CompanyId);
            await _cacheService.RemoveAsync(cacheKey);

            // Publish Integration Event to RabbitMQ Message Broker
            await _publishEndpoint.Publish<Shared.Events.IEmployeeCreatedEvent>(new {
                EmployeeId = addedUser.Id,
                FirstName = addedUser.userDetails?.FirstName ?? addedUser.FullName,
                LastName = addedUser.userDetails?.LastName ?? "",
                Email = addedUser.Email,
                DefaultShiftId = 1,
                TenantId = addedUser.TenantId
            });

            return addedUser;
        }
    }

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, ErrorOr<Users>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IRedisCacheService _cacheService;
        private readonly IWebHostEnvironment _env;

        public UpdateUserCommandHandler(IUserRepository userRepository,IMapper mapper, IRedisCacheService redisCacheService,IWebHostEnvironment env)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _cacheService = redisCacheService;
            _env = env;
        }

        public async Task<ErrorOr<Users>> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
        {

            var UserId = command.user.Id;

            //Handle Image
            if (command.image != null)
            {
                var imageDir = Path.Combine(_env.WebRootPath, "Uploads", "Images", UserId.ToString());
                if (!Directory.Exists(imageDir)) Directory.CreateDirectory(imageDir);

                var uniqueImageName = $"{Guid.NewGuid()}_{command.image.FileName}";
                var imagePath = Path.Combine(imageDir, uniqueImageName);

                using var imageStream = new FileStream(imagePath, FileMode.Create);
                await command.image.CopyToAsync(imageStream);

                // Save relative path in DB
                command.user.userDetails.Image = Path.Combine("Uploads", "Images", UserId.ToString(), uniqueImageName).Replace("\\", "/");
            }

            //Handle Signature
            if (command.signature != null)
            {
                var sigDir = Path.Combine(_env.WebRootPath, "Uploads", "Signatures", UserId.ToString());
                if (!Directory.Exists(sigDir)) Directory.CreateDirectory(sigDir);

                var uniqueSigName = $"{Guid.NewGuid()}_{command.signature.FileName}";
                var sigPath = Path.Combine(sigDir, uniqueSigName);

                using var sigStream = new FileStream(sigPath, FileMode.Create);
                await command.signature.CopyToAsync(sigStream);

                command.user.userDetails.Signature = Path.Combine("Uploads", "Signatures", UserId.ToString(), uniqueSigName).Replace("\\", "/");
            }

            var existingUser = await _userRepository.UserGetDataAsync(command.user.Id);

            if (existingUser == null)
                throw new KeyNotFoundException($"User with Id {command.user.Id} not found.");

            var updatedUser = await _userRepository.UpdateUserAsync(command.user);

            string cacheKey = CacheKeyHelper<Users>.GetAllByCompany(command.user.CompanyId);
            await _cacheService.RemoveAsync(cacheKey);

            return _mapper.Map<Users>(updatedUser);
        }
    }

    public class DeleteUserCommandHandler: IRequestHandler<DeleteUserCommand, ErrorOr<bool>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenUser _tokenUser;
        private readonly IRedisCacheService _cacheService;

        public DeleteUserCommandHandler(IUserRepository userRepository, ITokenUser tokenUser, IRedisCacheService cacheService)
        {
            _userRepository = userRepository;
            _tokenUser = tokenUser;
            _cacheService = cacheService;
        }
        public async Task<ErrorOr<bool>> Handle(DeleteUserCommand command, CancellationToken cancellationToken)
        {
            var user = await _userRepository.UserGetDataAsync(command.UserId);
            if(user == null)
            {
                return Errors.Common.DataNotFound;
            }
            return await _userRepository.DeleteUserAsync(user);
        }
    }
}

