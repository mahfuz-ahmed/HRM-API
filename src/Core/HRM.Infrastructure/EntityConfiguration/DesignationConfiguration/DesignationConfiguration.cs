using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.CompanyConfiguration
{
    public class DesignationConfiguration : BaseConfiguration<Designation>
    {
        public override void Configure(EntityTypeBuilder<Designation> builder)
        {
            base.Configure(builder);

            builder.ToTable("Designations");

            builder.Property(x => x.DesignationName)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.DesignationCode)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .HasDefaultValue(true);

            builder.HasIndex(x => new { x.TenantId, x.DesignationCode }).IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.CompanyId });

            builder.HasIndex(x => new { x.TenantId, x.DepartmentId });

            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Department)
                   .WithMany()
                   .HasForeignKey(x => x.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}