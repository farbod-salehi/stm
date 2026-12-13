using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Users
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);

        }

        private static void ConfigureTable(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", table => 
            {
                table.HasCheckConstraint(
                    "CK_Users_Role", 
                    "Role IN ('Admin', 'Consultant', 'Assistant')"
                    );
            });

            builder.HasKey(user => user.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<User> builder)
        {
            builder.Property(user => user.Email)
                .HasMaxLength(UserConstants.EmailMaxLength)
                .IsRequired();

            builder.Property(user => user.PasswordHash)
               .HasMaxLength(UserConstants.PasswordHashMaxLength)
               .IsRequired();

            builder.Property(user => user.FullName)
               .HasMaxLength(UserConstants.FullNameMaxLength)
               .IsRequired();

            builder.Property(user => user.Role)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(user => user.IsActive);

            builder.Property(user => user.IsVerified);

            builder.Property(user => user.UpdatedAt);

            builder.Property(user => user.CreatedAt);

            builder.Property(user => user.LastLoginAt);

            builder.Property(user => user.RowVersion)
                .IsRowVersion();

        }

        private static void ConfigureIndexes(EntityTypeBuilder<User> builder)
        {
            builder.HasIndex(user => user.TenantId)
                .HasDatabaseName("IX_Users_TenantId");

            builder.HasIndex(user => user.Email)
                .HasDatabaseName("IX_Users_Email")
                .IsUnique();
        }

        private static void ConfigureRelationships(EntityTypeBuilder<User> builder)
        {
            builder.HasOne(user => user.Tenant)
                .WithMany(tenant => tenant.Users)
                .HasForeignKey(user => user.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
