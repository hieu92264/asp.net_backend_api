using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiddleAspNet.Core.Persistence.Configurations;
using MiddleAspNet.Modules.Auth.Entities;

namespace MiddleAspNet.Modules.Auth.Persistence;

public sealed class UserConfiguration : BaseEntityConfiguration<User>
{
   protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
   {
      builder.ToTable("users");

      builder.Property(x => x.Username)
          .HasColumnName("username")
          .HasMaxLength(100)
          .IsRequired();

      builder.Property(x => x.Email)
          .HasColumnName("email")
          .HasMaxLength(255)
          .IsRequired();

      builder.Property(x => x.PasswordHash)
          .HasColumnName("password_hash")
          .HasMaxLength(500)
          .IsRequired();

      builder.Property(x => x.EmailVerifiedAt)
          .HasColumnName("email_verified_at");

      builder.HasIndex(x => x.Username)
          .IsUnique();

      builder.HasIndex(x => x.Email)
          .IsUnique();
   }
}