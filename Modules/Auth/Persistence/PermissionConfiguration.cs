using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiddleAspNet.Core.Persistence.Configurations;
using MiddleAspNet.Modules.Auth.Entities;

namespace MiddleAspNet.Modules.Auth.Persistence;

public sealed class PermissionConfiguration
    : BaseEntityConfiguration<Permission>
{
   protected override void ConfigureEntity(
       EntityTypeBuilder<Permission> builder)
   {
      builder.ToTable("permissions");

      builder.Property(x => x.Code)
          .HasColumnName("code")
          .HasMaxLength(150)
          .IsRequired();

      builder.Property(x => x.Name)
          .HasColumnName("name")
          .HasMaxLength(255)
          .IsRequired();

      builder.Property(x => x.Description)
          .HasColumnName("description")
          .HasMaxLength(1000);

      builder.HasIndex(x => x.Code)
          .IsUnique();
   }
}