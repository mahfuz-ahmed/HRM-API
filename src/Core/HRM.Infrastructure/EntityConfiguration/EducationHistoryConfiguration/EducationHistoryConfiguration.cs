using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.EducationHistoryConfiguration
{
    public class EducationHistoryConfiguration: BaseConfiguration<EducationHistory>
    {
        public override void Configure(EntityTypeBuilder<EducationHistory> builder)
        {
            base.Configure(builder);

            builder.ToTable("EducationHistory");

            builder.Property(x => x.Institute)
                  .HasMaxLength(200)
                  .IsRequired();

            builder.Property(x => x.Subject)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.PassingYear)
                   .IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.UserId, x.Institute, x.Subject })
                   .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.UserId });

            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
