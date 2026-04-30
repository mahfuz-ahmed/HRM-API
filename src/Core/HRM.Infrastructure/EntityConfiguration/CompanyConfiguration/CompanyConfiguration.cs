using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.CompanyConfiguration
{
    public class CompanyConfiguration : BaseConfiguration<Company>
    {
        public override void Configure(EntityTypeBuilder<Company> builder)
        {
            base.Configure(builder);

            builder.ToTable("Companies");

            builder.Property(x => x.Name)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.Email)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.Address)
                   .HasMaxLength(250)
                   .IsRequired();

            builder.Property(x => x.Web)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.Logo)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(x => x.Phone)
                   .IsRequired();

            builder.Property(x => x.Fax)
                   .IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.Email })
                   .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.Id });

            builder.HasIndex(x => new { x.TenantId, x.IsDeleted });

            builder.HasIndex(x => new { x.TenantId, x.Name });
        }
    }
}