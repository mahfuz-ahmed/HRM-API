using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.HolidaysConfiguration
{
    public class HolidaysConfiguration : BaseConfiguration<Holidays>
    {
        public override void Configure(EntityTypeBuilder<Holidays> builder)
        {
            base.Configure(builder);

            builder.ToTable("Holidays");

            builder.Property(x => x.HolidayName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Title)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.Date)
                   .IsRequired()
                   .HasColumnType("date");

            builder.Property(x => x.IsActive)
                   .HasDefaultValue(true)
                   .IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.Date })  // Company do not have two holiday on same date
                   .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.CompanyId });

            builder.HasIndex(x => new { x.TenantId, x.HolidayName });

            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
