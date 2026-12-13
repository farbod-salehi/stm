using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.ClientEngagement;

namespace STM.Infrastructure.Persistence.Configurations.ClientEngagement
{
    public sealed class SessionMaterialConfiguration : IEntityTypeConfiguration<SessionMaterial>
    {
        public void Configure(EntityTypeBuilder<SessionMaterial> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);

        }

        private static void ConfigureTable(EntityTypeBuilder<SessionMaterial> builder)
        {
            builder.ToTable("SessionMaterials");

            builder.HasKey(sessionMaterial => sessionMaterial.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<SessionMaterial> builder)
        {
            builder.Property(sessionMaterial => sessionMaterial.Title)
                .HasMaxLength(SessionMaterialConstants.TitleMaxLength)
                .IsRequired();

            builder.Property(sessionMaterial => sessionMaterial.Description);

            builder.Property(sessionMaterial => sessionMaterial.FileUrl)
                .IsRequired()
                .HasMaxLength(SessionMaterialConstants.FileUrlMaxLength);

            builder.Property(sessionMaterial => sessionMaterial.FileType)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(sessionMaterial => sessionMaterial.UploadedAt);

            builder.Property(sessionMaterial => sessionMaterial.UpdatedAt);

            builder.Property(sessionMaterial => sessionMaterial.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<SessionMaterial> builder)
        {
            builder.HasIndex(sessionMaterial => sessionMaterial.SessionId)
                .HasDatabaseName("IX_SessionMaterials_SessionId");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<SessionMaterial> builder)
        {
            builder.HasOne(sessionMaterial => sessionMaterial.Session)
                .WithMany(session => session.SessionMaterials)
                .HasForeignKey(sessionMaterial => sessionMaterial.SessionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sessionMaterial => sessionMaterial.UpdatedByUser)
               .WithMany()
               .HasForeignKey(sessionMaterial => sessionMaterial.UpdatedBy)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sessionMaterial => sessionMaterial.UploadedByUser)
               .WithMany()
               .HasForeignKey(sessionMaterial => sessionMaterial.UploadedBy)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
