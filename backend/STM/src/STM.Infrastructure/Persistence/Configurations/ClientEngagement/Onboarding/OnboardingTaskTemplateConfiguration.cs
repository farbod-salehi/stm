using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STM.Domain.Entities.ClientEngagement.Onboarding;

namespace STM.Infrastructure.Persistence.Configurations.ClientEngagement.Onboarding
{
    public sealed class OnboardingTaskTemplateConfiguration : IEntityTypeConfiguration<OnboardingTaskTemplate>
    {
        public void Configure(EntityTypeBuilder<OnboardingTaskTemplate> builder)
        {
            ConfigureTable(builder);

            ConfigureProperties(builder);

            ConfigureIndexes(builder);

            ConfigureRelationships(builder);
        }
        
        private static void ConfigureTable(EntityTypeBuilder<OnboardingTaskTemplate> builder)
        {
            builder.ToTable("OnboardingTaskTemplates", table => 
            {
                table.HasCheckConstraint(
                    "CK_OnboardingTaskTemplates_Order",
                    "[Order] >= 0");
            });

            builder.HasKey(onboardingTaskTemplate => onboardingTaskTemplate.Id);
        }
        private static void ConfigureProperties(EntityTypeBuilder<OnboardingTaskTemplate> builder)
        {
            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.Title)
                .HasMaxLength(OnboardingTaskTemplateConstants.TitleMaxLength)
                .IsRequired();

            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.Description);

            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.Order);

            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.CreatedAt);
                
            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.UpdatedAt);

            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.IsDeleted);

            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.DeletedAt);
            
            builder.Property(onboardingTaskTemplate => onboardingTaskTemplate.RowVersion)
                .IsRowVersion();
        }

        private static void ConfigureIndexes(EntityTypeBuilder<OnboardingTaskTemplate> builder)
        {
            builder.HasIndex(onboardingTaskTemplate => onboardingTaskTemplate.ConsultantId)
                .HasDatabaseName("IX_OnboardingTaskTemplates_ConsultantId")
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(onboardingTaskTemplate => new { onboardingTaskTemplate.ConsultantId, onboardingTaskTemplate.PackageId })
               .HasDatabaseName("IX_OnboardingTaskTemplates_ConsultantId_PackageId")
               .HasFilter("[IsDeleted] = 0");
        }


        private static void ConfigureRelationships(EntityTypeBuilder<OnboardingTaskTemplate> builder)
        {
            builder.HasOne(onboardingTaskTemplate => onboardingTaskTemplate.Consultant)
                .WithMany(user => user.OnboardingTaskTemplates)
                .HasForeignKey(onboardingTaskTemplate => onboardingTaskTemplate.ConsultantId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(onboardingTaskTemplate => onboardingTaskTemplate.Package)
               .WithMany(package => package.OnboardingTaskTemplates)
               .HasForeignKey(onboardingTaskTemplate => onboardingTaskTemplate.PackageId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(onboardingTaskTemplate => onboardingTaskTemplate.DeletedByUser)
                .WithMany()
                .HasForeignKey(onboardingTaskTemplate => onboardingTaskTemplate.DeletedBy)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
