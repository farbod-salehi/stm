using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Users
{
    public sealed class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(EntityTypeBuilder<UserSession> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<UserSession> builder)
        {
            builder.ToTable("UserSessions");

            builder.HasKey(userSession => userSession.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<UserSession> builder)
        {
            builder.Property(userSession => userSession.DeviceId)
                .HasMaxLength(UserSessionConstants.DeviceIdMaxLength)
                .IsRequired();

            builder.Property(userSession => userSession.DeviceName)
                .HasMaxLength(UserSessionConstants.DeviceNameMaxLength);

            builder.Property(userSession => userSession.CreatedAt);

            builder.Property(userSession => userSession.IsActive);

            builder.Property(userSession => userSession.LastActivityAt);

            builder.Property(userSession => userSession.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<UserSession> builder)
        {
            builder.HasIndex(userSession => userSession.UserId)
                .HasDatabaseName("IX_UserSessions_UserId");

            builder.HasIndex(userSession => new { userSession.UserId, userSession.DeviceId })
                .HasDatabaseName("IX_UserSessions_UserId_DeviceId");

            builder.HasIndex(userSession => userSession.DeviceId)
                .HasDatabaseName("IX_UserSessions_DeviceId");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<UserSession> builder)
        {
            builder.HasOne(userSession => userSession.User)
                .WithMany(user => user.UserSessions)
                .HasForeignKey(userSession => userSession.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
