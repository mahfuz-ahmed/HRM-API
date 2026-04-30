using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.CompanyConfiguration
{
    public class DepartmentConfiguration : BaseConfiguration<Department>
    {
        public override void Configure(EntityTypeBuilder<Department> builder)
        {
            base.Configure(builder);

            builder.ToTable("Departments");

            builder.Property(x => x.DepartmentCode)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(x => x.DepartmentName)
                   .HasMaxLength(120)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .HasDefaultValue(true);

            builder.HasIndex(x => new { x.TenantId, x.DepartmentCode }).IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.CompanyId });

            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}