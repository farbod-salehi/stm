using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Users;

namespace STM.Infrastructure.Persistence.Configurations.Users
{
    public sealed class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
    {
        public void Configure(EntityTypeBuilder<UserSettings> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureOwnerships(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<UserSettings> builder)
        {
            builder.ToTable("UserSettings");

            builder.HasKey(userSettings => userSettings.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<UserSettings> builder)
        {
            builder.Property(userSettings => userSettings.Timezone)
                .HasMaxLength(UserSettingsConstants.MaxTimezoneLength)
                .IsRequired();


            builder.Property(userSettings => userSettings.CreatedAt);

            builder.Property(userSettings => userSettings.UpdatedAt);

            builder.Property(userSettings => userSettings.RowVersion)
                .IsRowVersion();

        }

        private static void ConfigureIndexes(EntityTypeBuilder<UserSettings> builder)
        {
            builder.HasIndex(userSettings => userSettings.UserId)
                .HasDatabaseName("IX_UserSettings_UserId")
                .IsUnique();
        }

        private static void ConfigureRelationships(EntityTypeBuilder<UserSettings> builder)
        {
            builder.HasOne(userSettings => userSettings.User)
                .WithOne(user => user.UserSettings)
                .HasForeignKey<UserSettings>(userSettings => userSettings.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private static void ConfigureOwnerships(EntityTypeBuilder<UserSettings> builder)
        {
            builder.OwnsOne(userSettings => userSettings.NotificationPreferences,
               notificationPreferences =>
               {
                   notificationPreferences.Property(x => x.Email)
                   .HasColumnName("NotificationEmail");
                   notificationPreferences.Property(x => x.Sms)
                   .HasColumnName("NotificationSms");
                   notificationPreferences.Property(x => x.InApp)
                   .HasColumnName("NotificationInApp");
                   notificationPreferences.Property(x => x.Push)
                   .HasColumnName("NotificationPush");
                   notificationPreferences.Property(x => x.SessionReminderMinutes)
                   .HasColumnName("NotificationSessionReminderMinutes");
                   notificationPreferences.Property(x => x.DailySummary)
                   .HasColumnName("NotificationDailySummary");
                   notificationPreferences.Property(x => x.ClientMessageAlerts)
                   .HasColumnName("NotificationClientMessageAlerts");
                   notificationPreferences.Property(x => x.TaskAssignedAlerts)
                   .HasColumnName("NotificationTaskAssignedAlerts");
               });


            builder.OwnsOne(userSettings => userSettings.CalendarIntegrationToken,
                    calendarToken =>
                    {
                        calendarToken.Property(x => x.Provider)
                            .HasConversion<string>()
                            .HasMaxLength(50)
                            .HasColumnName("CalendarIntegrationTokenProvider");

                        calendarToken.Property(x => x.AccessToken)
                            .HasMaxLength(2000)
                            .HasColumnName("CalendarIntegrationTokenAccessToken");

                        calendarToken.Property(x => x.RefreshToken)
                            .HasMaxLength(2000)
                            .HasColumnName("CalendarIntegrationTokenRefreshToken");

                        calendarToken.Property(x => x.ExpiresAt)
                        .HasColumnName("CalendarIntegrationTokenExpiresAt");
                    });
        }

    }
}
