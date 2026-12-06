using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace STM.Domain.Exceptions
{
    public static class DomainErrors
    {
        public static class Tenant
        {
            public const string NameRequired = "Tenant.Name.IsRequired";
            public const string DomainRequired = "Tenant.Domain.IsRequired";
            public const string DomainLength = "Tenant.Domain.Length";
            public const string DomainContent = "Tenant.Domain.Content";       
            public const string DomainReservedWords = "Tenant.Domain.ReservedWords";
            public const string DomainHyphenPlacement = "Tenant.Domain.HyphenPlacement";
        }

        public static class User
        {
            public const string EmailRequired = "User.Email.IsRequired";
            public const string EmailInvalidFormat = "User.Email.InvalidFormat";
            public const string PasswordHashRequired = "User.PasswordHash.IsRequired";
            public const string FullNameRequired = "User.FullName.IsRequired";
            public const string RoleIsInvalid = "User.Role.IsInvalid";
            public const string RoleCannotBeAdmin = "User.Role.CannotBeAdmin";
            public const string TenantIdRequired = "User.TenantId.IsRequired";
        }

        public static class UserSettings
        {
            public const string TimezoneRequired = "UserSettings.Timezone.IsRequired";

            public const string UserIdRequired = "UserSettings.UserId.IsRequired";

            public const string NotificationPreferencesRequired = "UserSettings.NotificationPreferences.IsRequired";

            public const string TimezoneTooLong = "UserSettings.Timezone.TooLong";

            public const string InvalidSessionReminderMinutes = "UserSettings.NotificationPreferences.InvalidSessionReminderMinutes";

            public const string InvalidCalendarProvider = "UserSettings.CalendarIntegrationToken.InvalidCalendarProvider";

            public const string AccessTokenRequired = "UserSettings.CalendarIntegrationToken.AccessTokenRequired";

            public const string RefreshTokenRequired = "UserSettings.CalendarIntegrationToken.RefreshTokenRequired";

        }

        public static class Client
        {
            public const string TenantIdRequired = "Client.TenantId.IsRequired";
            public const string FullNameRequired = "Client.FullName.IsRequired";
            public const string FullNameTooLong = "Client.FullName.TooLong";
            public const string EmailInvalidFormat = "Client.Email.InvalidFormat";
            public const string PhoneTooLong = "Client.Phone.TooLong";
            public const string StatusIsInvalid = "Client.Status.IsInvalid";
            public const string TimezoneRequired = "Client.Timezone.IsRequired";
            public const string TimezoneTooLong = "Client.Timezone.TooLong";
            public const string SourceIsInvalid = "Client.Source.IsInvalid";
            public const string IsAlreadyDeleted = "Client.Delete.IsAlreadyDeleted";
            public const string DeletedByRequired = "Client.Delete.DeletedByRequired";
            public const string CannotUpdateDeletedClient = "Client.Update.CannotUpdateDeletedClient";
        }

        public static class ClientTimeline
        {
            public const string ClientIdRequired = "ClientTimeline.ClientId.IsRequired";

            public const string EventTypeIsInvalid = "ClientTimeline.EventType.IsInvalid";

            public const string OccurredAtIsInvalid = "ClientTimeline.OccurredAt.IsInvalid";

            public const string ConsultantIdIsInvalid = "ClientTimeline.ConsultantId.IsInvalid";
        }

        public static class ClientNote
        {
            public const string ClientIdIsRequired = "ClientNote.ClientId.IsRequired";

            public const string ConsultantIdIsRequired = "ClientNote.ConsultantId.IsRequired";

            public const string ContentIsRequired = "ClientNote.Content.IsRequired";

         }

        public static class ClientDocument
        {
            public const string ClientIdIsRequired = "ClientDocument.ClientId.IsRequired";

            public const string UploadedByUserIdIsRequired = "ClientDocument.UploadedByUserId.IsRequired";

            public const string FileUrlIsRequired = "ClientDocument.FileUrl.IsRequired";

            public const string FileUrlIsTooLong = "ClientDocument.FileUrl.IsTooLong";

            public const string TypeIsInvalid = "ClientDocument.Type.IsInvalid";
        }

        public static class UserLoginAttempt
        {
            public const string UserIdIsInvalid = "UserLoginAttempt.UserId.IsInvalid";

            public const string EmailIsRequired = "UserLoginAttempt.Email.IsRequired";

            public const string EmailIsTooLong = "UserLoginAttempt.Email.IsTooLong";

            public const string EmailInvalidFormat = "UserLoginAttempt.Email.InvalidFormat";

            public const string IpAddressIsTooLong = "UserLoginAttempt.IpAddress.IsTooLong";

            public const string UserAgentIsTooLong = "UserLoginAttempt.UserAgent.IsTooLong";

            public const string DeviceIdIsTooLong = "UserLoginAttempt.DeviceId.IsTooLong";
        }

        public static class LeadForm
        {
            public const string TenantIdIsRequired = "LeadForm.TenantId.IsRequired";

            public const string TitleIsRequired = "LeadForm.Title.IsRequired";

            public const string TitleIsTooLong = "LeadForm.Title.IsTooLong";

            public const string DescriptionIsTooLong = "LeadForm.Description.IsTooLong";

            public const string FieldsJsonIsRequired = "LeadForm.FieldsJson.IsRequired";

            public const string CannotUpdateDeletedLeadForm = "LeadForm.Update.CannotUpdateDeletedLeadForm";

            public const string IsAlreadyDeleted = "LeadForm.Delete.IsAlreadyDeleted";

            public const string DeletedByIsRequired = "LeadForm.Delete.DeletedByRequired";
        }

        public static class LeadFormSubmission
        {
            public const string LeadFormIdIsRequired = "LeadFormSubmission.LeadFormId.IsRequired";

            public const string FullNameIsRequired = "LeadFormSubmission.FullName.IsRequired";

            public const string FullNameIsTooLong = "LeadFormSubmission.FullName.IsTooLong";

            public const string EmailIsTooLong = "LeadFormSubmission.Email.IsTooLong";
            
            public const string EmailInvalidFormat = "LeadFormSubmission.Email.InvalidFromat";

            public const string PhoneIsTooLong = "LeadFormSubmission.Phone.IsTooLong";

            public const string AnswersJsonIsRequired = "LeadFormSubmission.AnswersJson.IsRequired";
        }

        public static class DiscoveryCall
        {
            public const string ClientIdIsRequired = "DiscoveryCall.ClientId.IsRequired";

            public const string ScheduledAtIsInvalid = "DiscoveryCall.ScheduledAt.IsInvalid";

            public const string DurationMinutesIsInvalid = "DiscoveryCall.DurationMinutes.IsInvalid";

            public const string StatusIsInvalid = "DiscoveryCall.Status.IsInvalid";

            public const string OutcomeIsInvalid = "DiscoveryCall.Outcome.IsInvalid";

            public const string NotesIsTooLong = "DiscoveryCall.Notes.IsTooLong";

            public const string ExternalEventIdIsTooLong = "DiscoveryCall.ExternalEventId.IsTooLong";

            public const string CannotUpdateDeletedDiscoveryCall = "DiscoveryCall.Update.CannotUpdateDeletedDiscoveryCall";

            public const string IsAlreadyDeleted = "DiscoveryCall.Delete.IsAlreadyDeleted";

            public const string DeletedByIsRequired = "DiscoveryCall.Delete.DeletedByIsRequired";

            public const string CannotRescheduleUnlessScheduled = "DiscoveryCall.ScheduledAt.CannotEditUnlessScheduled";

            public const string CannotEditDurationUnlessScheduled = "DiscoveryCall.DurationMinutes.CannotEditUnlessScheduled";

            public const string CannotEditStatusUnlessScheduled = "DiscoveryCall.Status.CannotEditUnlessScheduled";
        }

        public static class Package
        {
            public const string TenantIdIsRequired = "Package.TenantId.IsRequired";

            public const string NameIsRequired = "Package.Name.IsRequired";

            public const string NameIsTooLong = "Package.Name.IsToolong";

            public const string DescriptionIsTooLong = "Package.Description.IsToolong";

            public const string PriceIsInvalid = "Package.Price.IsInvalid";

            public const string SessionsIncludedIsInvalid = "Package.SessionsIncluded.IsInvalid";

            public const string CannotUpdateDeletedPackage = "Package.Update.CannotUpdateDeletedPackage";

            public const string IsAlreadyDeleted = "Package.Delete.IsAlreadyDeleted";

            public const string DeletedByIsRequired = "Package.Delete.DeletedByIsRequired";
        }

        public static class Proposal
        {
            public const string ClientIdIsRequired = "Proposal.ClientId.IsRequired";

            public const string PackageIdIsRequired = "Proposal.PackageId.IsRequired";

            public const string PackageNameIsRequired = "Proposal.PackageName.IsRequired";

            public const string PackageNameIsTooLong = "Proposal.PackageName.IsTooLong";

            public const string PackageDescriptionIsTooLong = "Proposal.PackageDescription.IsTooLong";

            public const string PackagePriceIsInvalid = "Proposal.PackagePrice.IsInvalid";

            public const string PackageSessionsIncludedIsInvalid = "Proposal.PackageSessionsIncluded.IsInvalid";

            public const string NotesIsTooLong = "Proposal.Notes.IsTooLong";

            public const string CannotUpdateDeletedProposal = "Proposal.Update.IsDeleted";

            public const string OnlyDraftProposalsCanBeUpdated = "Proposal.Update.IsNotInDraftStatus";

            public const string CannotSendDeletedProposal = "Proposal.Send.IsDeleted";

            public const string CannotAcceptDeletedProposal = "Proposal.Accept.IsDeleted";

            public const string CannotRejectDeletedProposal = "Proposal.Reject.IsDeleted";

            public const string OnlyDraftProposalsCanBeSent = "Proposal.Send.IsNotInDraftStatus";

            public const string OnlySentProposalsCanBeAccepted = "Proposal.Accept.IsNotInSentStatus";

            public const string OnlySentProposalsCanBeRejected = "Proposal.Reject.IsNotInSentStatus";

            public const string OnlyDraftedProposalsCanBeDeleted = "Proposal.Delete.IsNotInDraftStatus";

            public const string IsAlreadyDeleted = "Proposal.Delete.IsAlreadyDeleted";

            public const string DeletedByIsRequired = "Proposal.Delete.DeletedByIsRequired";

        }

        public static class Session
        {
            public const string ConsultantIdIsRequired = "Session.ConsultantId.IsRequired";

            public const string ProposalIdIsRequired = "Session.ProposalId.IsRequired";

            public const string TitleIsRequired = "Session.Title.IsRequired";

            public const string TitleIsTooLong = "Session.Title.IsTooLong";

            public const string DescriptionIsTooLong = "Session.Description.IsTooLong";

            public const string TimeRangeIsInvalid = "Session.TimeRange.IsInvalid";

            public const string StartTimeIsInvalid = "Session.StartTime.IsInvalid";

            public const string EndTimeIsInvalid = "Session.EndTime.IsInvalid";

            public const string MeetingUrlIsRequired = "Session.MeetingUrl.IsRequired";

            public const string MeetingUrlMustBeEmpty = "Session.MeetingUrl.MustBeEmpty";

            public const string MeetingUrlIsInvalid = "Session.MeetingUrl.IsInvalid";

            public const string MeetingUrlIsTooLong = "Session.MeetingUrl.IsTooLong";

            public const string LocationIsRequired = "Session.Location.IsRequired";

            public const string LocationIsTooLong = "Session.Location.IsTooLong";

            public const string LocationMustBeEmpty = "Session.Location.MustBeEmpty";

            public const string ExternalEventIdIsTooLong = "Session.ExternalEventId.IsTooLong";

            public const string ReminderJobIdIsTooLong = "Session.ReminderJobId.IsTooLong";

            public const string SessionModeCannotBeChangedAfterCreation = "Session.IsOnline.CannotBeChanged";

            public const string OnlyScheduledSessionCanBeUpdated = "Session.Update.IsNotInScheduledStatus";

            public const string CannotUpdateDeletedSession = "Session.Update.IsDeleted";

            public const string OnlyScheduledSessionCanBeCompleted = "Session.MarkAsCompleted.IsNotInScheduledStatus";

            public const string CannotMarkAsCompletedDeletedSession = "Session.MarkAsCompleted.IsDeleted";

            public const string OnlyScheduledSessionCanBeCancelled = "Session.MarkAsCancelled.IsNotInScheduledStatus";

            public const string CannotMarkAsCancelledDeletedSession = "Session.MarkAsCancelled.IsDeleted";

            public const string IsAlreadyDeleted = "Session.Delete.IsAlreadyDeleted";

            public const string OnlyScheduledSessionCanBeDeleted = "Session.Delete.IsNotInScheduledStatus";

            public const string DeletedByIsRequired = "Session.Delete.DeletedByIsRequired";


        }

        public static class SessionMaterial
        {
            public const string SessionIdIsRequired = "SessionMaterial.SessionId.IsRequired";

            public const string TitleIsRequired = "SessionMaterial.Title.IsRequired";

            public const string TitleIsTooLong = "SessionMaterial.Title.IsTooLong";

            public const string DescriptionIsTooLong = "SessionMaterial.Description.IsTooLong";

            public const string FileUrlIsRequired = "SessionMaterial.FileUrl.IsRequired";

            public const string FileUrlIsTooLong = "SessionMaterial.FileUrl.IsTooLong";

            public const string FileTypeIsInvalid = "SessionMaterial.FileType.IsInvalid";

            public const string UploadedByIsRequired = "SessionMaterial.UploadedBy.IsRequired";

            public const string UpdatedByIsRequired = "SessionMaterial.UpdatedBy.IsRequired";
        }

        public static class OnboardingTaskTemplate
        {
            public const string ConsultantIdIsRequired = "OnboardingTaskTemplate.ConsultantId.IsRequired";

            public const string PackageIdIsInvalid = "OnboardingTaskTemplate.PackageId.IsInvalid";

            public const string TitleIsRequired = "OnboardingTaskTemplate.Title.IsRequired";

            public const string TitleIsTooLong = "OnboardingTaskTemplate.Title.IsTooLong";

            public const string DescriptionIsTooLong = "OnboardingTaskTemplate.Description.IsTooLong";

            public const string OrderIsInvalid = "OnboardingTaskTemplate.Order.IsInvalid";

            public const string CannotUpdateDeletedTemplate = "OnboardingTaskTemplate.Update.IsDeleted";

            public const string IsAlreadyDeleted = "OnboardingTaskTemplate.Delete.IsAlreadyDeleted";

            public const string DeletedByIsRequired = "OnboardingTaskTemplate.Delete.DeletedByIsRequired";
        }

        public static class OnboardingTask
        {
            public const string ProposalIdIsRequired = "OnboardingTask.ProposalId.IsRequired";
            public const string TitleIsRequired = "OnboardingTask.Title.IsRequired";
            public const string TitleIsTooLong = "OnboardingTask.Title.IsTooLong";
            public const string DescriptionIsTooLong = "OnboardingTask.Description.IsTooLong";
            public const string OrderIsInvalid = "OnboardingTask.Order.IsInvalid";
            public const string CompletedAtIsInvalid = "OnboardingTask.CompletedAt.IsInvalid";
            public const string CannotUpdateDeletedTask = "OnboardingTask.Update.IsDeleted";
            public const string IsAlreadyDeleted = "OnboardingTask.Delete.IsAlreadyDeleted";
            public const string DeletedByIsRequired = "OnboardingTask.Delete.DeletedByIsRequired";
            public const string CannotMarkCompletedDeletedTask = "OnboardingTask.MarkAsCompleted.IsDeleted";
            public const string OnlyPendingTaskCanBeCompleted = "OnboardingTask.MarkAsCompleted.IsNotPending";
            public const string CannotMarkSkippedDeletedTask = "OnboardingTask.MarkAsSkipped.IsDeleted";
            public const string OnlyPendingTaskCanBeSkipped = "OnboardingTask.MarkAsSkipped.IsNotPending";
        }

        public static class Otp
        {
            public const string EmailIsRequired = "Otp.Email.IsRequired";

            public const string EmailIsTooLong = "Otp.Email.IsTooLong";

            public const string EmailIsInvalid = "Otp.Email.IsInvalid";

            public const string UserIdIsInvalid = "Otp.UserId.IsInvalid";

            public const string HashedCodeIsRequired = "Otp.HashedCode.IsRequired";

            public const string HashedCodeIsTooLong = "Otp.HashedCode.IsTooLong";

            public const string ExpiresAtIsInvalid = "Otp.ExpiresAt.IsInvalid";

            public const string PurposeIsInvalid = "Otp.Purpose.IsInvalid";

        }

        public static class RefreshToken
        {
            public const string UserIdIsRequired = "RefreshToken.UserId.IsRequired";

            public const string TokenHashIsRequired = "RefreshToken.TokenHash.IsRequired";

            public const string TokenHashIsTooLong = "RefreshToken.TokenHash.IsTooLong";

            public const string ExpiresAtIsInvalid = "RefreshToken.ExpiresAt.IsInvalid";

            public const string DeviceIdIsRequired = "RefreshToken.DeviceId.IsRequired";

            public const string DeviceIdIsTooLong = "RefreshToken.DeviceId.IsTooLong";

            public const string IpAddressIsTooLong = "RefreshToken.IpAddress.IsTooLong";
            
            public const string IpAddressIsInvalid = "RefreshToken.IpAddress.IsInvalid";

            public const string UserAgentIsTooLong = "RefreshToken.UserAgent.IsTooLong";

        }

        public static class UserSession
        {
            public const string UserIdIsRequired = "UserSession.UserId.IsRequired";

            public const string DeviceIdIsRequired = "UserSession.DeviceId.IsRequired";

            public const string DeviceIdIsTooLong = "UserSession.DeviceId.IsTooLong";

            public const string DeviceNameIsTooLong = "UserSession.DeviceName.IsTooLong";

            public const string IsAlreadyInactive = "UserSession.Deactivate.IsAlreadyInactive";

            public const string InactiveSessionDoesNotHaveActivity = "UserSession.LastActivityAt.IsNotActive";

            public const string LastActivityAtIsInvalid = "UserSession.LastActivityAt.IsInvalid";
        }
    }
}
