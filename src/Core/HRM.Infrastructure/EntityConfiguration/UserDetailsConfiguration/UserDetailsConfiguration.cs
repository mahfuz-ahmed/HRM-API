using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Infrastructure.EntityConfiguration.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Infrastructure.EntityConfiguration.EmployeeConfiguration
{
    public class UserDetailsConfiguration : BaseConfiguration<UserDetails>
    {
        public override void Configure(EntityTypeBuilder<UserDetails> builder)
        {
            base.Configure(builder);

            builder.ToTable("UserDetails");

            builder.Property(x => x.FirstName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.LastName)
                   .HasMaxLength(100);

            builder.Property(x => x.Gender)
                   .HasMaxLength(20);

            builder.Property(x => x.BirthDate)
                   .IsRequired();

            builder.Property(x => x.NIDNumber)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(x => x.PresentAddress)
                   .HasMaxLength(250);

            builder.Property(x => x.PermanentAddress)
                   .HasMaxLength(250);

            builder.Property(x => x.About)
                   .HasMaxLength(500);

            builder.Property(x => x.Image)
                   .HasMaxLength(500);

            builder.Property(x => x.Signature)
                   .HasMaxLength(500);

            builder.HasIndex(x => new { x.TenantId, x.UserId }).IsUnique();

            builder.HasOne(x => x.User)
                   .WithOne(x => x.userDetails)
                   .HasForeignKey<UserDetails>(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Department)
                   .WithMany()
                   .HasForeignKey(x => x.DepartmentId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Designation)
                   .WithMany()
                   .HasForeignKey(x => x.DesignationId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}