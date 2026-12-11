using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Authentication;

namespace STM.Infrastructure.Persistence.Configurations.Authentication
{
    public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            builder.HasKey(refreshToken => refreshToken.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(refreshToken => refreshToken.TokenHash)
                .HasMaxLength(256)
                .IsRequired();

            builder.Property(refreshToken => refreshToken.ExpiresAt);

            builder.Property(refreshToken => refreshToken.CreatedAt);

            builder.Property(refreshToken => refreshToken.DeviceId)
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(refreshToken => refreshToken.IpAddress)
                .HasMaxLength(64);

            builder.Property(refreshToken => refreshToken.UserAgent)
                .HasMaxLength(256);

            builder.Property(refreshToken => refreshToken.RowVersion)
                .IsRowVersion();

        }

        private static void ConfigureIndexes(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasIndex(refreshToken => refreshToken.UserId)
                .HasDatabaseName("IX_RefreshTokens_UserId");

            builder.HasIndex(refreshToken => refreshToken.TokenHash)
                .HasDatabaseName("IX_RefreshTokens_TokenHash")
                .IsUnique();

            builder.HasIndex(refreshToken => refreshToken.ExpiresAt)
                .HasDatabaseName("IX_RefreshTokens_ExpiresAt");

            builder.HasIndex(refreshToken => new {  refreshToken.UserId ,refreshToken.DeviceId })
                .HasDatabaseName("IX_RefreshTokens_UserId_DeviceId");

        }

        private static void ConfigureRelationships(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasOne(refreshToken => refreshToken.User)
                .WithMany(user => user.RefreshTokens)
                .HasForeignKey(refreshToken => refreshToken.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
