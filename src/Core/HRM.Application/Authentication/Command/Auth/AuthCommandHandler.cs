using AutoMapper;
using HRM.Application.Common.Exceptions;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace HRM.Application
{
    public class SignUpCommandHandler : IRequestHandler<SignUpCommand, CommandCompanyDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<Users> _passwordHasher;
        private readonly ILogger<SignUpCommandHandler> _logger;

        public SignUpCommandHandler(IUserRepository userRepository,IMapper mapper,IPasswordHasher<Users> passwordHasher, ILogger<SignUpCommandHandler> logger)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }


        public async Task<CommandCompanyDto> Handle(SignUpCommand command, CancellationToken cancellationToken)
        {
            var email = command.signUpDto.Email.Trim().ToLower();

            var exist = await _userRepository.UserGetDataByEmailAsync(email);

            if (exist != null)
                throw new AlreadyExist("Email already exists");

            var tenantId = Guid.NewGuid();

            var company = _mapper.Map<Company>(command.signUpDto);
            company.TenantId = tenantId;
            company.CreatedAt = DateTime.UtcNow;

            var user = _mapper.Map<Users>(command.signUpDto.UserDto);
            user.TenantId = tenantId;
            user.Email = email;
            user.CreatedAt = DateTime.UtcNow;

            if (user.userDetails != null)
            {
                user.userDetails.TenantId = tenantId;
                user.userDetails.CreatedAt = DateTime.UtcNow;
            }

            user.Password = _passwordHasher.HashPassword(user, command.signUpDto.UserDto.Password);

            try
            {
                await _userRepository.SignUpAsync(company, user);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error during signup for email: {Email}", email);
                throw;
            }

            return command.signUpDto;
        }
    }
}

