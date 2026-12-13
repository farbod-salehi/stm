using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Clients;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Clients
{
    public sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);

        }

        private static void ConfigureTable(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients", table =>
            {
                table.HasCheckConstraint(
                    "CK_Clients_Status",
                    "Status IN ('Lead', 'Active', 'Paused', 'Completed')"
                    );

                table.HasCheckConstraint(
                    "CK_Clients_Source",
                    "Source IS NULL OR Source IN ('Manual', 'LinkedIn', 'Website', 'Referral', 'Other')"
                    );
            });

            builder.HasKey(client => client.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<Client> builder)
        {
            builder.Property(client => client.FullName)
                .HasMaxLength(ClientConstants.MaxFullNameLength)
                .IsRequired();

            builder.Property(client => client.Email)
               .HasMaxLength(320);

            builder.Property(client => client.Phone)
               .HasMaxLength(ClientConstants.MaxPhoneLength);

            builder.Property(client => client.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(client => client.Timezone)
               .HasMaxLength(ClientConstants.MaxTimezoneLength)
               .IsRequired();

            builder.Property(client => client.Source)
                .HasConversion<string>()
                .HasMaxLength(30);
            
            builder.Property(client => client.CreatedAt);

            builder.Property(client => client.UpdatedAt);

            builder.Property(client => client.IsDeleted);

            builder.Property(client => client.DeletedAt);

            builder.Property(client => client.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<Client> builder)
        {
            builder.HasIndex(client => client.TenantId)
                .HasDatabaseName("IX_Clients_TenantId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(client => new { client.TenantId, client.Status })
                .HasDatabaseName("IX_Clients_TenantId_Status")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(client => new { client.TenantId, client.Phone })
                .HasDatabaseName("IX_Clients_TenantId_Phone")
                .HasFilter("[IsDeleted] = 0")
                .IsUnique();

            builder.HasIndex(client => new { client.TenantId, client.Email })
                .HasDatabaseName("IX_Clients_TenantId_Email")
                .HasFilter("[IsDeleted] = 0")
                .IsUnique();
        }

        private static void ConfigureRelationships(EntityTypeBuilder<Client> builder)
        {
            builder.HasOne(client => client.Tenant)
                .WithMany(tenant => tenant.Clients)
                .HasForeignKey(client => client.TenantId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(client => client.DeletedByUser)
                .WithMany()
                .HasForeignKey(client => client.DeletedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
