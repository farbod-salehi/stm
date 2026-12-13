using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Tenants;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations
{
    public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

        }

        private static void ConfigureTable(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("Tenants");

            builder.HasKey(tenant => tenant.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<Tenant> builder)
        {
            builder.Property(tenant => tenant.Name)
                .HasMaxLength(TenantConstants.NameMaxLength)
                .IsRequired();

            builder.Property(tenant => tenant.Domain)
               .HasMaxLength(TenantConstants.DomainMaxLength)
               .IsRequired();

            builder.Property(tenant => tenant.CreatedAt);

            builder.Property(tenant => tenant.UpdatedAt);

            builder.Property(tenant => tenant.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<Tenant> builder)
        {
            builder.HasIndex(tenant => tenant.Domain)
                .HasDatabaseName("IX_Tenants_Domain")
                .IsUnique();
        }


    }
}
