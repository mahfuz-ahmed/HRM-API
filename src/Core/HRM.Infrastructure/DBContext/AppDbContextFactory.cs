using HRM.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HRM.Infrastructure.DBContext
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../HRM.API"))
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<AppDbContext>();
            var connectionString = configuration.GetConnectionString("ConnectionString");

            builder.UseSqlServer(connectionString);

            // Dummy tenant provider for design time
            var dummyTenantProvider = new DummyTenantProvider();

            return new AppDbContext(builder.Options, dummyTenantProvider);
        }

        private class DummyTenantProvider : ITenantProvider
        {
            public Guid TenantId => Guid.Empty;
            public int CompanyId => 0;
            public int UserId => 0;
        }
    }
}

