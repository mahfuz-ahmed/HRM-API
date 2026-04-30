using HRM.Domain.Models.Entity.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.Common
{
    public class BaseConfiguration<T> : IEntityTypeConfiguration<T> where T : Base
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            // Primary Key
            builder.HasKey(x => x.Id);

            // Audit Fields
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();

            builder.Property(x => x.CreatedBy)
                   .IsRequired();

            builder.Property(x => x.UpdatedAt)
                   .IsRequired(false);

            builder.Property(x => x.UpdatedBy)
                   .IsRequired(false);

            // Soft Delete
            builder.Property(x => x.IsDeleted)
                   .HasDefaultValue(false);

            builder.Property(x => x.DeletedAt)
                   .IsRequired(false);

            // Multi-Tenant
            builder.Property(x => x.TenantId)
                   .IsRequired();

            builder.HasIndex(x => x.TenantId);

            // Concurrency
            builder.Property(x => x.RowVersion)
                   .IsRowVersion();
        }
    }
}