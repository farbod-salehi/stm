using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.ClientEngagement.Onboarding;

namespace STM.Infrastructure.Persistence.Configurations.ClientEngagement.Onboarding
{
    public sealed class OnboardingTaskConfiguration: IEntityTypeConfiguration<OnboardingTask>
    {
        public void Configure(EntityTypeBuilder<OnboardingTask> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(EntityTypeBuilder<OnboardingTask> builder)
        {
            builder.ToTable("OnboardingTasks", table =>
            {
                table.HasCheckConstraint(
                    "CK_OnboardingTasks_Status", 
                    "Status IN ('Pending', 'Completed', 'Skipped')");
            });

            builder.HasKey(onboardingTask => onboardingTask.Id);
        }

        private static void ConfigureProperties(EntityTypeBuilder<OnboardingTask> builder)
        {
            builder.Property(onboardingTask => onboardingTask.Title)
                .HasMaxLength(OnboardingTaskConstants.TitleMaxLength)
                .IsRequired();

            builder.Property(onboardingTask => onboardingTask.Description);

            builder.Property(onboardingTask => onboardingTask.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(onboardingTask => onboardingTask.Order);

            builder.Property(onboardingTask => onboardingTask.DueDate);

            builder.Property(onboardingTask => onboardingTask.CompletedAt);

            builder.Property(onboardingTask => onboardingTask.CreatedAt);

            builder.Property(onboardingTask => onboardingTask.UpdatedAt);

            builder.Property(onboardingTask => onboardingTask.IsDeleted);

            builder.Property(onboardingTask => onboardingTask.DeletedAt);

            builder.Property(onboardingTask => onboardingTask.DeletedBy);

            builder.Property(onboardingTask => onboardingTask.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<OnboardingTask> builder)
        {
            builder.HasIndex(onboardingTask => onboardingTask.ProposalId)
                .HasDatabaseName("IX_OnboardingTasks_ProposalId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(onboardingTask => new { onboardingTask.ProposalId, onboardingTask.Order })
               .HasDatabaseName("IX_OnboardingTasks_ProposalId_Order")
               .HasFilter("[IsDeleted] = 0")
               .IsUnique();
        }

        private static void ConfigureRelationships(EntityTypeBuilder<OnboardingTask> builder)
        {
            builder.HasOne(onboardingTask => onboardingTask.Proposal)
                .WithMany(proposal => proposal.OnboardingTasks)
                .HasForeignKey(onboardingTask => onboardingTask.ProposalId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(onboardingTask => onboardingTask.DeletedByUser)
                .WithMany()
                .HasForeignKey(onboardingTask => onboardingTask.DeletedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
