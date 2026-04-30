using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRM.Infrastructure.EntityConfiguration.PoliciesConfiguration
{
    public class PoliciesConfiguration: BaseConfiguration<Policies>
    {
        public override void Configure(EntityTypeBuilder<Policies> builder)
        {
            base.Configure(builder);

            builder.ToTable("Policies");

            builder.Property(x => x.Description)
                   .HasMaxLength(1000)
                   .IsRequired();

            builder.Property(x => x.CreatedDate)
                   .IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.DepartmentId });

            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Department)
                   .WithMany()
                   .HasForeignKey(x => x.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
