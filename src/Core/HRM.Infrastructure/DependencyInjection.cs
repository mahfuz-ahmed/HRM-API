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
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using HRM.Application;
using StackExchange.Redis;
using HRM.Application.Service;
using HRM.Infrastructure.Service;
using HRM.Application.IRepository;
using HRM.Infrastructure.Repository;
using HRM.Application.IRepository.Authentication;
using HRM.Infrastructure.Repository.Authentication;
using Microsoft.IdentityModel.Tokens;
using HRM.Application.Common.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using HRM.Domain.Configuration;
using HRM.Domain.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using MassTransit;
using Polly;
using Polly.Extensions.Http;
using System.Net.Http;
using Shared.Saga;
using HRM.Application.Consumers;

namespace HRM.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, ConfigurationManager config)
        {
            services
                .AddAuth(config)
                .AddPersistence(config);

            services.AddMassTransit(x =>
            {
                x.AddConsumer<RollbackEmployeeConsumer>();
                x.AddSagaStateMachine<OnboardingSaga, OnboardingSagaState>()
                    .EntityFrameworkRepository(r =>
                    {
                        r.ExistingDbContext<AppDbContext>();
                        r.UseSqlServer();
                    });

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(config["RabbitMQ:Host"] ?? "localhost", "/", h =>
                    {
                        h.Username(config["RabbitMQ:Username"] ?? "guest");
                        h.Password(config["RabbitMQ:Password"] ?? "guest");
                    });
                    cfg.ConfigureEndpoints(context);
                });
            });

            return services;
        }
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserDetailsRepository, UserDetailsRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IHolidaysRepository, HolidaysRepository>();
            services.AddScoped<IDesignationRepository, DesignationRepository>();
            services.AddScoped<IEducationHistoryRepository, EducationHistoryRepository>();
            services.AddScoped<IAttendanceStatusRepository, AttendanceStatusRepository>();
            services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
            services.AddScoped<IBankInformationRepository, BankInformationRepository>();
            services.AddScoped<IPaySlipRepository, PaySlipRepository>();
            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IUserAttendanceRepository, UserAttendanceRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<ITokenUser, TokenUser>();
            services.AddScoped<HRM.Application.IRepository.ATS.IJobPostingRepository, HRM.Infrastructure.Repository.ATS.JobPostingRepository>();
            services.AddScoped<HRM.Application.IRepository.ATS.ICandidateRepository, HRM.Infrastructure.Repository.ATS.CandidateRepository>();
            services.AddScoped<HRM.Application.IRepository.Performance.IAppraisalRepository, HRM.Infrastructure.Repository.Performance.AppraisalRepository>();
            services.AddScoped<HRM.Application.IRepository.LeaveManagement.ILeavePolicyRepository, HRM.Infrastructure.Repository.LeaveManagement.LeavePolicyRepository>();
            services.AddScoped<HRM.Application.IRepository.Workflow.IWorkflowRepository, HRM.Infrastructure.Repository.Workflow.WorkflowRepository>();
            services.AddScoped<HRM.Application.IRepository.SaaS.ISubscriptionRepository, HRM.Infrastructure.Repository.SaaS.SubscriptionRepository>();
            services.AddScoped<ITenantProvider, TenantProviderService>();

            var redisConnectionString = configuration["Redis:ConnectionString"];
            services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString));
            services.AddSingleton<IRedisCacheService, RedisCacheService>();

            services.AddHttpClient("StripeClient")
                .AddPolicyHandler(GetRetryPolicy())
                .AddPolicyHandler(GetCircuitBreakerPolicy());

            services.AddScoped<IPaymentService, StripePaymentService>();

            return services;
        }

        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }

        private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
        }

        public static IServiceCollection AddAuth(this IServiceCollection services, ConfigurationManager config)
        {
            var jwtSettings = config.GetSection("Jwt").Get<JwtSettings>();

            services.Configure<JwtSettings>(config.GetSection("Jwt"));

            // Prevent claim type mapping to ensure custom claim names (like TenantId) are preserved
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // Production true
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings!.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key!))
                };
            });

            services.AddAuthorization();
            return services;     
        }
    }
}

