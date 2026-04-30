
using HRM.Application.Service;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using HRM.Application.Common.Interfaces;

namespace HRM.Test
{
    public class EmployeeRepositoryTests
    {
        private readonly Mock<IRedisCacheService> _mockCacheService;
        private readonly Mock<ITenantProvider> _mockTenantProvider;
        private readonly AppDbContext _dbContext;
        private readonly IPasswordHasher<Users> _passwordHasher = new PasswordHasher<Users>();
        private readonly UserRepository _repository;

        public EmployeeRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "HRM_TestDB")
                .Options;

            _mockTenantProvider = new Mock<ITenantProvider>();
            _mockTenantProvider.Setup(p => p.TenantId).Returns(Guid.NewGuid());

            _dbContext = new AppDbContext(options, _mockTenantProvider.Object);
            _mockCacheService = new Mock<IRedisCacheService>();
            //_repository = new UserRepository(_dbContext, _mockCacheService.Object, _passwordHasher);    //Fix it next time
        }

        [Fact]
        public async Task AddEmployeeAsync_Should_Add_To_Db_And_Set_Cache()
        {
            // Arrange
            var user = new Users
            {
                Id = 1,
                CompanyId = 1,
                FullName = "Test User",
                Email = "test@example.com",
                Password ="Mahfzu123@",
                IsActive = true,
                IsAdmin = false,
                JoinDate = DateTime.Now,
                CreatedBy = 1,
                CreatedAt = DateTime.Now,
                TenantId = Guid.NewGuid()
            };

            // Act
            var result = await _repository.AddUserAsync(user);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test User", result.FullName);
            Assert.Single(_dbContext.Users); // Make sure it's saved in DB
            _mockCacheService.Verify(c => c.SetAsync(It.IsAny<string>(), It.IsAny<Users>(), It.IsAny<TimeSpan>()), Times.Once);
        }
    }
}
