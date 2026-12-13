using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Leads;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Leads
{
    public sealed class DiscoveryCallConfiguration : IEntityTypeConfiguration<DiscoveryCall>
    {
        public void Configure(EntityTypeBuilder<DiscoveryCall> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);

        }
        private static void ConfigureTable(EntityTypeBuilder<DiscoveryCall> builder)
        {
            builder.ToTable("DiscoveryCalls", table => 
            {
                table.HasCheckConstraint("CK_DiscoveryCalls_Status", "Status IN ('Scheduled', 'Completed', 'No_Show')");

                table.HasCheckConstraint("CK_DiscoveryCalls_Outcome", "Outcome IS NULL OR Outcome IN ('Qualified', 'NotQualified', 'NoShow')");

                table.HasCheckConstraint("CK_DiscoveryCalls_DurationMinutes", "DurationMinutes > 0");
            });

            builder.HasKey(discoveryCall => discoveryCall.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<DiscoveryCall> builder)
        {
            builder.Property(discoveryCall => discoveryCall.ScheduledAt);

            builder.Property(discoveryCall => discoveryCall.DurationMinutes);

            builder.Property(discoveryCall => discoveryCall.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(discoveryCall => discoveryCall.Outcome)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(discoveryCall => discoveryCall.Notes);

            builder.Property(discoveryCall => discoveryCall.ExternalEventId).
                HasMaxLength(DiscoveryCallConstants.ExternalEventIdMaxLength);

            builder.Property(discoveryCall => discoveryCall.CreatedAt);

            builder.Property(discoveryCall => discoveryCall.UpdatedAt);

            builder.Property(discoveryCall => discoveryCall.IsDeleted);

            builder.Property(discoveryCall => discoveryCall.DeletedAt);

            builder.Property(discoveryCall => discoveryCall.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<DiscoveryCall> builder)
        {
            builder.HasIndex(discoveryCall => discoveryCall.ClientId)
                .HasDatabaseName("IX_DiscoveryCalls_ClientId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(discoveryCall => discoveryCall.ScheduledAt)
               .HasDatabaseName("IX_DiscoveryCalls_ScheduledAt")
               .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(discoveryCall => discoveryCall.Status)
               .HasDatabaseName("IX_DiscoveryCalls_Status")
               .HasFilter("[IsDeleted] = 0");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<DiscoveryCall> builder)
        {
            builder.HasOne(discoveryCall => discoveryCall.Client)
                .WithMany(client => client.DiscoveryCalls)
                .HasForeignKey(discoveryCall => discoveryCall.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(discoveryCall => discoveryCall.DeletedByUser)
                .WithMany()
                .HasForeignKey(discoveryCall => discoveryCall.DeletedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
