using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.EmployeeConfiguration
{
    public class UserConfiguration : BaseConfiguration<Users>
    {
        public override void Configure(EntityTypeBuilder<Users> builder)
        {
            base.Configure(builder);

            builder.ToTable("Users");

            builder.Property(x => x.FullName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.Email)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.Password)
                   .IsRequired();

            builder.Property(x => x.JoinDate)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .HasDefaultValue(true);

            builder.Property(x => x.IsAdmin)
                   .HasDefaultValue(false);

            builder.HasIndex(x => new { x.TenantId, x.Email })
                   .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.Id });
            builder.HasIndex(x => new { x.TenantId, x.IsDeleted });

            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.userDetails)
                   .WithOne()
                   .HasForeignKey<UserDetails>(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}