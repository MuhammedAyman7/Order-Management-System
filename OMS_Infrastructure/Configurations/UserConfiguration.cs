using Microsoft.EntityFrameworkCore;
using OMS_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OMS_Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Username).IsRequired().HasMaxLength(50);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);
            builder.Property(u => u.PasswordHash).IsRequired();
            builder.Property(u => u.Role).IsRequired();
            builder.Property(u => u.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedAt).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            builder.Property(u => u.Address).HasMaxLength(500);
            builder.Property(u => u.Phone).HasMaxLength(20).IsRequired();
            builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Username).IsUnique();
            builder.HasIndex(u => u.Email).IsUnique().HasFilter("[IsDeleted] = 0");
            builder.HasIndex(u => u.Username).IsUnique().HasFilter("[IsDeleted] = 0");

        }
    }
}