using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Clients;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Clients
{
    public sealed class ClientNoteConfiguration : IEntityTypeConfiguration<ClientNote>
    {
        public void Configure(EntityTypeBuilder<ClientNote> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<ClientNote> builder)
        {
            builder.ToTable("ClientNotes");

            builder.HasKey(clientNote => clientNote.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<ClientNote> builder)
        {
            builder.Property(clientNote => clientNote.Content)
                .IsRequired();

            builder.Property(clientNote => clientNote.CreatedAt);

            builder.Property(clientNote => clientNote.UpdatedAt);

            builder.Property(clientNote => clientNote.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<ClientNote> builder)
        {
            builder.HasIndex(clientNote => clientNote.ClientId)
                .HasDatabaseName("IX_ClientNotes_ClientId");

            builder.HasIndex(clientNote => clientNote.ConsultantId)
                .HasDatabaseName("IX_ClientNotes_ConsultantId");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<ClientNote> builder)
        {
            builder.HasOne(clientNote => clientNote.Client)
                .WithMany(client => client.ClientNotes)
                .HasForeignKey(clientNote => clientNote.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(clientNote => clientNote.Consultant)
                .WithMany()
                .HasForeignKey(clientNote => clientNote.ConsultantId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
