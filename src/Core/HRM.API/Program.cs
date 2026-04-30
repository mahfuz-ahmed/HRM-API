using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Infrastructure;
using Microsoft.EntityFrameworkCore;
using HRM.Application;
using HRM.Application.IRepository.Authentication;
using HRM.Infrastructure.Repository.Authentication;
using HRM.AP.Common.Middleware;
using Microsoft.AspNetCore.Identity;
using Serilog;
using Shared.Middleware;


var builder = WebApplication.CreateBuilder(args);
builder.Configuration["Urls"] = "http://localhost:5000";

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("ApplicationName", "HRM.API")
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();


// Step 2: Register services (Controllers, Swagger, EF Core Db context, AutoMapper, PasswordHasher, Application & Infrastructure layers)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("ConnectionString")!);

builder.Services.AddDbContext<AppDbContext>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionString")));

builder.Services.AddScoped<IPasswordHasher<Users>, PasswordHasher<Users>>();
builder.Services.AddAutoMapper(config => { }, AppDomain.CurrentDomain.GetAssemblies());
// Json Serialization
builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

// Register custom services for application and infrastructure layers
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();


// Step 3: Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin()
                     .AllowAnyMethod()
                     .AllowAnyHeader();
    });
});


// Step 4: Build the app (finalize DI and middleware pipeline)
var app = builder.Build();


// Step 5: Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseRouting();
app.UseCors();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging();
app.UseGlobalExceptionMiddleware();  // remove this after emplement ErrorOr
app.UseAuthentication();
app.UseAuthorization();
app.UseHealthChecks("/health");
app.UseStaticFiles();              // serve wwwroot for image and signature host


// Step 6: Map controllers and run the application
app.MapControllers();             
app.Run();                     

