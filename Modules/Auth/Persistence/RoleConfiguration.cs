using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiddleAspNet.Core.Persistence.Configurations;
using MiddleAspNet.Modules.Auth.Entities;

namespace MiddleAspNet.Modules.Auth.Persistence;

public sealed class RoleConfiguration : BaseEntityConfiguration<Role>
{
   protected override void ConfigureEntity(EntityTypeBuilder<Role> builder)
   {
      builder.ToTable("roles");

      builder.Property(r => r.Code)
            .HasColumnName("code")
            .HasMaxLength(100)
            .IsRequired();

      builder.Property(r => r.Name)
            .HasColumnName("name")
            .HasMaxLength(255)
            .IsRequired();

      builder.Property(r => r.Description)
            .HasColumnName("description")
            .HasMaxLength(500);

      builder.HasIndex(r => r.Code)
            .IsUnique();
   }
}