using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Clients;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Clients
{
    public class ClientTimelineConfiguration : IEntityTypeConfiguration<ClientTimeline>
    {
        public void Configure(EntityTypeBuilder<ClientTimeline> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);

        }

        private static void ConfigureTable(EntityTypeBuilder<ClientTimeline> builder)
        {
            builder.ToTable("ClientTimelines");

            builder.HasKey(clientTimeline => clientTimeline.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<ClientTimeline> builder)
        {
            builder.Property(clientTimeline => clientTimeline.EventType);

            builder.Property(clientTimeline => clientTimeline.OccurredAt);

            builder.Property(clientTimeline => clientTimeline.MetadataJson);

            builder.Property(clientTimeline => clientTimeline.CreatedAt);

            builder.Property(clientTimeline => clientTimeline.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<ClientTimeline> builder)
        {
            builder.HasIndex(clientTimeline => new { clientTimeline.ClientId, clientTimeline.OccurredAt })
                .HasDatabaseName("IX_ClientTimeline_ClientId_OccurredAt");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<ClientTimeline> builder)
        {
            builder.HasOne(clientTimeline => clientTimeline.Client)
                .WithMany(client => client.ClientTimelines)
                .HasForeignKey(clientTimeline => clientTimeline.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(clientTimeline => clientTimeline.Consultant)
                .WithMany()
                .HasForeignKey(clientTimeline => clientTimeline.ConsultantId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
