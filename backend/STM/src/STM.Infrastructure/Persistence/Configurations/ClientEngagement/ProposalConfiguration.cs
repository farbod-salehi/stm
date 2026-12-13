using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.ClientEngagement;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.ClientEngagement
{
    public sealed class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
    {
        public void Configure(EntityTypeBuilder<Proposal> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);

        }

        private static void ConfigureTable(EntityTypeBuilder<Proposal> builder)
        {
            builder.ToTable("Proposals", table =>
            {
                table.HasCheckConstraint(
                    "CK_Proposals_Status", 
                    "Status IN ('Draft', 'Sent', 'Accepted', 'Rejected')"
                    );

                table.HasCheckConstraint(
                    "CK_Proposals_Status_IsActive",
                    "(Status = 'Accepted' AND IsActive = 1) OR (Status <> 'Accepted' AND IsActive = 0)"
                    );
            });

            builder.HasKey(proposal => proposal.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<Proposal> builder)
        {
            builder.Property(proposal => proposal.PackageName)
                .HasMaxLength(ProposalConstants.PackageNameMaxLength)
                .IsRequired();

            builder.Property(proposal => proposal.PackageDescription);

            builder.Property(proposal => proposal.PackagePrice)
                .HasPrecision(10, 2);

            builder.Property(proposal => proposal.PackageSessionsIncluded);

            builder.Property(proposal => proposal.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(proposal => proposal.IsActive);

            builder.Property(proposal => proposal.SentAt);

            builder.Property(proposal => proposal.RespondedAt);

            builder.Property(proposal => proposal.Notes);

            builder.Property(proposal => proposal.CreatedAt);

            builder.Property(proposal => proposal.UpdatedAt);

            builder.Property(proposal => proposal.IsDeleted);

            builder.Property(proposal => proposal.DeletedAt);

            builder.Property(proposal => proposal.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<Proposal> builder)
        {
            builder.HasIndex(proposal => proposal.ClientId)
                .HasDatabaseName("IX_Proposals_ClientId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(proposal => proposal.PackageId)
                .HasDatabaseName("IX_Proposals_PackageId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(proposal => proposal.Status)
                .HasDatabaseName("IX_Proposals_Status")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(proposal => proposal.ClientId)
                .HasDatabaseName("IX_Proposals_ClientId_IsActive")
                .HasFilter("[IsActive] = 1 AND [IsDeleted] = 0")
                .IsUnique();
        }
        private static void ConfigureRelationships(EntityTypeBuilder<Proposal> builder)
        {
            builder.HasOne(proposal => proposal.Client)
                .WithMany(client => client.Proposals)
                .HasForeignKey(proposal => proposal.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(proposal => proposal.Package)
                .WithMany(package => package.Proposals)
                .HasForeignKey(proposal => proposal.PackageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(proposal => proposal.DeletedByUser)
                .WithMany()
                .HasForeignKey(proposal => proposal.DeletedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
