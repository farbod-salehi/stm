using Microsoft.EntityFrameworkCore;
using STM.Domain.Entities.Authentication;
using STM.Domain.Entities.ClientEngagement;
using STM.Domain.Entities.ClientEngagement.Onboarding;
using STM.Domain.Entities.Clients;
using STM.Domain.Entities.Leads;
using STM.Domain.Entities.Tenants;
using STM.Domain.Entities.Users;


namespace STM.Infrastructure.Persistence
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Tenant> Tenants => Set<Tenant>();

        public DbSet<User> Users => Set<User>();

        public DbSet<UserLoginAttempt> UserLoginAttempts => Set<UserLoginAttempt>();

        public DbSet<UserSession> UserSessions => Set<UserSession>();

        public DbSet<UserSettings> UserSettings => Set<UserSettings>();

        public DbSet<Client> Clients => Set<Client>();

        public DbSet<ClientDocument> ClientDocuments => Set<ClientDocument>();

        public DbSet<ClientNote> ClientNotes => Set<ClientNote>();

        public DbSet<ClientTimeline> ClientTimelines => Set<ClientTimeline>();

        public DbSet<DiscoveryCall> DiscoveryCalls => Set<DiscoveryCall>();

        public DbSet<LeadForm> LeadForms => Set<LeadForm>();

        public DbSet<LeadFormSubmission> LeadFormSubmissions => Set<LeadFormSubmission>();

        public DbSet<Otp> Otps => Set<Otp>();

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        public DbSet<OnboardingTask> OnboardingTasks => Set<OnboardingTask>();

        public DbSet<OnboardingTaskTemplate> OnboardingTaskTemplates => Set<OnboardingTaskTemplate>();

        public DbSet<Package> Packages => Set<Package>();

        public DbSet<Proposal> Proposals => Set<Proposal>();

        public DbSet<Session> Sessions => Set<Session>();

        public DbSet<SessionMaterial> SessionMaterials => Set<SessionMaterial>();


    }
}
