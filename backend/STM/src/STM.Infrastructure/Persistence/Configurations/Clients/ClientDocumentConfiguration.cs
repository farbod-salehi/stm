using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Clients;

namespace STM.Infrastructure.Persistence.Configurations.Clients
{
    public sealed class ClientDocumentConfiguration : IEntityTypeConfiguration<ClientDocument>
    {

        public void Configure(EntityTypeBuilder<ClientDocument> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);

        }

        private static void ConfigureTable(EntityTypeBuilder<ClientDocument> builder)
        {
            builder.ToTable("ClientDocuments", table => 
            {
                table.HasCheckConstraint(
                    "CK_ClientDocuments_Type", 
                    "Type IN ('Discovery', 'Proposal', 'Onboarding', 'Session', 'Contract', 'Invoice', 'Receipt', 'General')"
                    );
            });

            builder.HasKey(clientDocument => clientDocument.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<ClientDocument> builder)
        {
            builder.Property(clientDocument => clientDocument.FileUrl)
                .HasMaxLength(ClientDocumentConstants.FileUrlMaxLength)
                .IsRequired();

            builder.Property(clientDocument => clientDocument.Type)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(clientDocument => clientDocument.UploadedAt);

            builder.Property(clientDocument => clientDocument.UpdatedAt);

            builder.Property(clientDocument => clientDocument.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<ClientDocument> builder)
        {
            builder.HasIndex(clientDocument => clientDocument.ClientId)
                .HasDatabaseName("IX_ClientDocuments_ClientId");

            builder.HasIndex(clientDocument => new { clientDocument.ClientId, clientDocument.Type })
               .HasDatabaseName("IX_ClientDocuments_ClientId_Type");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<ClientDocument> builder)
        {
            builder.HasOne(clientDocument => clientDocument.Client)
                .WithMany(client => client.ClientDocuments)
                .HasForeignKey(clientDocument => clientDocument.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(clientDocument => clientDocument.UploadedByUser)
                .WithMany()
                .HasForeignKey(clientDocument => clientDocument.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
