using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Leads;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Leads
{
    public sealed class LeadFormConfiguration : IEntityTypeConfiguration<LeadForm>
    {
        public void Configure(EntityTypeBuilder<LeadForm> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<LeadForm> builder)
        {
            builder.ToTable("LeadForms");

            builder.HasKey(leadForm => leadForm.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<LeadForm> builder)
        {
            builder.Property(leadForm => leadForm.Title)
                .HasMaxLength(LeadFormConstants.TitleMaxLength)
                .IsRequired();

            builder.Property(leadForm => leadForm.Description)
                .HasMaxLength(LeadFormConstants.DescriptionMaxLength);

            builder.Property(leadForm => leadForm.FieldsJson)
                .IsRequired();

            builder.Property(leadForm => leadForm.IsActive);

            builder.Property(leadForm => leadForm.CreatedAt);

            builder.Property(leadForm => leadForm.UpdatedAt);

            builder.Property(leadForm => leadForm.IsDeleted);

            builder.Property(leadForm => leadForm.DeletedAt);

            builder.Property(leadForm => leadForm.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<LeadForm> builder)
        {
            builder.HasIndex(leadForm => leadForm.TenantId)
                .HasDatabaseName("IX_LeadForms_TenantId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(leadForm => new { leadForm.TenantId, leadForm.IsActive })
               .HasDatabaseName("IX_LeadForms_TenantId_IsActive")
               .HasFilter("[IsDeleted] = 0");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<LeadForm> builder)
        {
            builder.HasOne(leadForm => leadForm.Tenant)
               .WithMany(tenant => tenant.LeadForms)
               .HasForeignKey(leadForm => leadForm.TenantId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(leadForm => leadForm.DeletedByUser)
                .WithMany()
                .HasForeignKey(leadForm => leadForm.DeletedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
