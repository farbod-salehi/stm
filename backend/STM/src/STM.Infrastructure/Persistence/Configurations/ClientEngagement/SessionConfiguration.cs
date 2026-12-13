using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.ClientEngagement;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Infrastructure.Persistence.Configurations.ClientEngagement
{
    public sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable("Sessions", table =>
            {
                table.HasCheckConstraint("CK_Sessions_TimeRange", "StartTime < EndTime");

                table.HasCheckConstraint("CK_Sessions_Status", "Status IN ('Scheduled','Completed','Cancelled')");

            });

            builder.HasKey(session => session.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<Session> builder)
        {
            builder.Property(session => session.Title)
                .HasMaxLength(SessionConstants.TitleMaxLength)
                .IsRequired();

            builder.Property(session => session.Description);

            builder.Property(session => session.StartTime);

            builder.Property(session => session.EndTime);

            builder.Property(session => session.Status)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(session => session.ExternalEventId)
                .HasMaxLength(SessionConstants.ExternalEventIdMaxLength);

            builder.Property(session => session.ReminderJobId)
                .HasMaxLength(SessionConstants.ReminderJobIdMaxLength);

            builder.Property(session => session.MeetingUrl)
                .HasMaxLength(SessionConstants.MeetingUrlMaxLength);

            builder.Property(session => session.Location)
                .HasMaxLength(SessionConstants.LocationMaxLength);

            builder.Property(session => session.IsOnline);

            builder.Property(session => session.CreatedAt);

            builder.Property(session => session.UpdatedAt);

            builder.Property(session => session.IsDeleted);

            builder.Property(session => session.DeletedAt);

            builder.Property(session => session.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<Session> builder)
        {
            builder.HasIndex(session => new { session.ConsultantId, session.StartTime })
                .HasDatabaseName("IX_Sessions_ConsultantId_StartTime")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(session => session.ProposalId)
                .HasDatabaseName("IX_Sessions_ProposalId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(session => new { session.ProposalId, session.StartTime })
                .HasDatabaseName("IX_Sessions_ProposalId_StartTime")
                .HasFilter("[IsDeleted] = 0")
                .IsUnique();
        }

        private static void ConfigureRelationships(EntityTypeBuilder<Session> builder)
        {
            builder.HasOne(session => session.Consultant)
                .WithMany(user => user.Sessions)
                .HasForeignKey(session => session.ConsultantId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(session => session.Proposal)
                .WithMany(proposal => proposal.Sessions)
                .HasForeignKey(session => session.ProposalId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(session => session.DeletedByUser)
                .WithMany()
                .HasForeignKey(session => session.DeletedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
