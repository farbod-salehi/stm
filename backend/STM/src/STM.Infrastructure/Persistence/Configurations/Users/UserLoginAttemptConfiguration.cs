using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Users;


namespace STM.Infrastructure.Persistence.Configurations.Users
{
    public sealed class UserLoginAttemptConfiguration : IEntityTypeConfiguration<UserLoginAttempt>
    {
        public void Configure(EntityTypeBuilder<UserLoginAttempt> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<UserLoginAttempt> builder)
        {
            builder.ToTable("UserLoginAttempts");

            builder.HasKey(userLoginAttempt => userLoginAttempt.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<UserLoginAttempt> builder)
        {
            builder.Property(userLoginAttempt => userLoginAttempt.Email)
                .HasMaxLength(UserLoginAttemptConstants.EmailMaxLength)
                .IsRequired();

            builder.Property(userLoginAttempt => userLoginAttempt.IsSuccessful);

            builder.Property(userLoginAttempt => userLoginAttempt.IpAddress)
                .HasMaxLength(UserLoginAttemptConstants.IpAddressMaxLength);

            builder.Property(userLoginAttempt => userLoginAttempt.UserAgent)
                .HasMaxLength(UserLoginAttemptConstants.UserAgentMaxLength);

            builder.Property(userLoginAttempt => userLoginAttempt.DeviceId)
                .HasMaxLength(UserLoginAttemptConstants.DeviceIdMaxLength);

            builder.Property(userLoginAttempt => userLoginAttempt.CreatedAt);

            builder.Property(userLoginAttempt => userLoginAttempt.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<UserLoginAttempt> builder)
        {
            builder.HasIndex(userLoginAttempt => userLoginAttempt.UserId)
                .HasDatabaseName("IX_UserLoginAttempts_UserId");

            builder.HasIndex(userLoginAttempt => userLoginAttempt.Email)
                .HasDatabaseName("IX_UserLoginAttempts_Email");

            builder.HasIndex(userLoginAttempt => userLoginAttempt.IpAddress)
                .HasDatabaseName("IX_UserLoginAttempts_IpAddress");

            builder.HasIndex(userLoginAttempt => userLoginAttempt.DeviceId)
                .HasDatabaseName("IX_UserLoginAttempts_DeviceId");

            builder.HasIndex(userLoginAttempt => userLoginAttempt.CreatedAt)
                .HasDatabaseName("IX_UserLoginAttempts_CreatedAt");

        }

        private static void ConfigureRelationships(EntityTypeBuilder<UserLoginAttempt> builder)
        {
            builder.HasOne(userLoginAttempt => userLoginAttempt.User)
                .WithMany(user => user.UserLoginAttempts)
                .HasForeignKey(userLoginAttempt => userLoginAttempt.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
