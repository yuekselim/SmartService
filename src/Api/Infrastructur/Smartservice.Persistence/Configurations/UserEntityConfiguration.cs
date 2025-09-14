using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartService.Domain.Entities;
using SmartService.Persistence;

namespace Smartservice.Persistence.Configurations
{
    public class UserEntityConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", SmartServiceContext.DEFAULT_SCHEMA);
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Username).HasMaxLength(100);
            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);
            builder.Property(u => u.RoleId).IsRequired();
            builder.Property(u => u.CreatedAt).HasColumnType("datetimeoffset(3)").IsRequired();
            builder.Property(u => u.UpdatedAt).HasColumnType("datetimeoffset(3)");
            builder.Property(u => u.RowVersion).IsRowVersion();
            builder.Property(u => u.IsActive).HasDefaultValue(true);
            builder.Property(u => u.Email).HasMaxLength(200);
            builder.Property(u => u.EmailNormalized).HasMaxLength(200);
            builder.HasIndex(u => u.EmailNormalized).IsUnique();
            builder.Property(u => u.LastLoginAt).HasColumnType("datetimeoffset(3)");
            builder.Property(u => u.PasswortSalt).IsRequired().HasMaxLength(200);
        }
    }
}
