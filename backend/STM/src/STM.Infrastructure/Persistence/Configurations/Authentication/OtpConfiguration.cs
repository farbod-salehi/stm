using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Authentication;

namespace STM.Infrastructure.Persistence.Configurations.Authentication
{
    public sealed class OtpConfiguration : IEntityTypeConfiguration<Otp>
    {
        public void Configure(EntityTypeBuilder<Otp> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }
        private static void ConfigureTable(EntityTypeBuilder<Otp> builder)
        {
            builder.ToTable("Otps", table =>
            {
                table.HasCheckConstraint(
                    "CK_OTPs_Purpose",
                    "Purpose IN ('SignUp' , 'SignIn', 'ForgotPassword', 'ResetPassword', 'ChangeEmail')");
            });

            builder.HasKey(otp => otp.Id);
        }
        private static void ConfigureProperties(EntityTypeBuilder<Otp> builder)
        {
            builder.Property(otp => otp.Email)
                .IsRequired()
                .HasMaxLength(OtpConstants.EmailMaxLength);

            builder.Property(otp => otp.HashedCode)
                .IsRequired()
                .HasMaxLength(OtpConstants.HashedCodeMaxLength);

            builder.Property(otp => otp.ExpiresAt);

            builder.Property(otp => otp.Attempts);

            builder.Property(otp => otp.Purpose)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(otp => otp.RowVersion)
                .IsRowVersion();

        }
        private static void ConfigureIndexes(EntityTypeBuilder<Otp> builder)
        {
        
            builder.HasIndex(otp => otp.UserId)
                .HasDatabaseName("IX_OTPs_UserId");

            builder.HasIndex(otp => otp.ExpiresAt)
                .HasDatabaseName("IX_OTPs_ExpiresAt");

            builder.HasIndex(otp => new { otp.Email, otp.Purpose })
                .HasDatabaseName("IX_OTPs_Email_Purpose");
        }
        private static void ConfigureRelationships(EntityTypeBuilder<Otp> builder)
        {
            builder.HasOne(otp => otp.User)
                .WithMany(user => user.Otps)
                .HasForeignKey(otp => otp.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
