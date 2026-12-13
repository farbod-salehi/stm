using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.ClientEngagement;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.ClientEngagement
{
    public sealed class PackageConfiguration : IEntityTypeConfiguration<Package>
    {
        public void Configure(EntityTypeBuilder<Package> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<Package> builder)
        {
            builder.ToTable("Packages", table =>
            {
                table.HasCheckConstraint("CK_Packages_Price", "Price >= 0");
                table.HasCheckConstraint("CK_Packages_SessionsIncluded", "SessionsIncluded >= 0");
            });

            builder.HasKey(package => package.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<Package> builder)
        {
            builder.Property(package => package.Name)
                .HasMaxLength(PackageConstants.NameMaxLength)
                .IsRequired();

            builder.Property(package => package.Description);

            builder.Property(package => package.Price)
                .HasPrecision(10, 2);

            builder.Property(package => package.SessionsIncluded);

            builder.Property(package => package.CreatedAt);

            builder.Property(package => package.UpdatedAt);

            builder.Property(package => package.IsDeleted);

            builder.Property(package => package.DeletedAt);

            builder.Property(package => package.RowVersion)
                .IsRowVersion();

        }

        private static void ConfigureIndexes(EntityTypeBuilder<Package> builder)
        {
            builder.HasIndex(package => package.TenantId)
                .HasDatabaseName("IX_Packages_TenantId")
                .HasFilter("[IsDeleted] = 0");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<Package> builder)
        {
            builder.HasOne(package => package.Tenant)
                .WithMany(tenant => tenant.Packages)
                .HasForeignKey(package => package.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(package => package.DeletedByUser)
               .WithMany()
               .HasForeignKey(package => package.DeletedBy)
               .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
