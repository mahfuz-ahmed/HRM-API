using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRM.Infrastructure.EntityConfiguration.BankInformationConfiguration
{
    public class BankInformationConfiguration: BaseConfiguration<BankInformation>
    {
        public override void Configure(EntityTypeBuilder<BankInformation> builder)
        {
            base.Configure(builder);

            builder.ToTable("BankInformation");

            builder.Property(x => x.BankName)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.BranchName)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.AccountNumber)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.UserId })
                   .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.UserId });

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
