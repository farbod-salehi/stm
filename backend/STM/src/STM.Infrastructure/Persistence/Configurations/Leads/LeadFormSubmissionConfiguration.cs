using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.Leads;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.Leads
{
    public sealed class LeadFormSubmissionConfiguration : IEntityTypeConfiguration<LeadFormSubmission>
    {
        public void Configure(EntityTypeBuilder<LeadFormSubmission> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }
        private static void ConfigureTable(EntityTypeBuilder<LeadFormSubmission> builder)
        {
            builder.ToTable("LeadFormSubmissions");

            builder.HasKey(leadFormSubmission => leadFormSubmission.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<LeadFormSubmission> builder)
        {
            builder.Property(leadFormSubmission => leadFormSubmission.FullName)
                .HasMaxLength(LeadFormSubmissionConstants.FullNameMaxLength)
                .IsRequired();

            builder.Property(leadFormSubmission => leadFormSubmission.Email)
                .HasMaxLength(LeadFormSubmissionConstants.EmailMaxLength);

            builder.Property(leadFormSubmission => leadFormSubmission.Phone)
                .HasMaxLength(LeadFormSubmissionConstants.PhoneMaxLength);

            builder.Property(leadFormSubmission => leadFormSubmission.AnswersJson)
                .IsRequired();

            builder.Property(leadFormSubmission => leadFormSubmission.SubmittedAt);

            builder.Property(leadFormSubmission => leadFormSubmission.RowVersion)
                .IsRowVersion();

        }

        private static void ConfigureIndexes(EntityTypeBuilder<LeadFormSubmission> builder)
        {
            builder.HasIndex(leadFormSubmission => leadFormSubmission.LeadFormId)
               .HasDatabaseName("IX_LeadFormSubmissions_LeadFormId");
               
            builder.HasIndex(leadFormSubmission => leadFormSubmission.SubmittedAt)
               .HasDatabaseName("IX_LeadFormSubmissions_SubmittedAt");
        }

        private static void ConfigureRelationships(EntityTypeBuilder<LeadFormSubmission> builder)
        {
            builder.HasOne(leadFormSubmission => leadFormSubmission.LeadForm)
               .WithMany(leadForm => leadForm.LeadFormSubmissions)
               .HasForeignKey(leadFormSubmission => leadFormSubmission.LeadFormId)
               .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
