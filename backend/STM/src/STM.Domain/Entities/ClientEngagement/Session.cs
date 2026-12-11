using STM.Domain.Exceptions;


namespace STM.Domain.Entities.ClientEngagement
{
    public sealed class Session
    {
        private const int TitleMaxLength = 200;

        private const int DescriptionMaxLength = 5000;

        private const int MeetingUrlMaxLength = 500;

        private const int LocationMaxLength = 300;

        private const int ExternalEventIdMaxLength = 200;

        private const int ReminderJobIdMaxLength = 100;

        private Session() { /* EF Core construction */ }

        private Session(Guid consultantId, Guid proposalId, string title, string? description, DateTimeOffset startTime, 
            DateTimeOffset endTime,  string? externalEventId, string? reminderJobId, string? meetingUrl, string? location,bool isOnline)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateConsultantId(consultantId));
            errors.AddRange(ValidateProposalId(proposalId));
            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));
            errors.AddRange(ValidateTimeRange(startTime, endTime));
            errors.AddRange(ValidateExternalEventId(externalEventId));
            errors.AddRange(ValidateReminderJobId(reminderJobId));
            errors.AddRange(ValidateSessionMode(isOnline, meetingUrl, location));
            

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Id = Guid.NewGuid();
            ConsultantId = consultantId;
            ProposalId = proposalId;
            SetTitle(title);
            SetDescription(description);
            SetExternalEventId(externalEventId);
            SetReminderJobId(reminderJobId);
            SetMeetingUrl(meetingUrl);
            SetLocation(location);
            StartTime = startTime;
            EndTime = endTime;
            IsOnline = isOnline;
            Status = SessionStatus.Scheduled;
            CreatedAt = DateTimeOffset.UtcNow;
            UpdatedAt = null;
            IsDeleted = false;
            DeletedAt = null;
            DeletedBy = null;
        }
        public static Session CreateOnlineSession(Guid consultantId, Guid proposalId, string title, string? description, DateTimeOffset startTime,
            DateTimeOffset endTime, string? externalEventId, string? reminderJobId, string meetingUrl)
        {
            return new(consultantId, proposalId, title, description, startTime, endTime, externalEventId, reminderJobId, meetingUrl, null, true);
        }

        public static Session CreateOfflineSession(Guid consultantId, Guid proposalId, string title, string? description, DateTimeOffset startTime,
            DateTimeOffset endTime, string? externalEventId, string? reminderJobId, string location)
        {
            return new(consultantId, proposalId, title, description, startTime, endTime, externalEventId, reminderJobId, null, location, false);
        }

        private void UpdateDetails(string title, string? description, DateTimeOffset startTime,
            DateTimeOffset endTime, string? externalEventId, string? reminderJobId, string? meetingUrl, string? location, bool isOnline)
        {
            if(IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.CannotUpdateDeletedSession)]);

            if(Status != SessionStatus.Scheduled)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.OnlyScheduledSessionCanBeUpdated)]);

            if (isOnline != IsOnline)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.SessionModeCannotBeChangedAfterCreation)]);


            List<DomainError> errors = [];

            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));
            errors.AddRange(ValidateTimeRange(startTime, endTime));
            errors.AddRange(ValidateExternalEventId(externalEventId));
            errors.AddRange(ValidateReminderJobId(reminderJobId));
            errors.AddRange(ValidateSessionMode(isOnline, meetingUrl, location));


            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            SetTitle(title);
            SetDescription(description);
            SetExternalEventId(externalEventId);
            SetReminderJobId(reminderJobId);
            SetMeetingUrl(meetingUrl);
            SetLocation(location);
            StartTime = startTime;
            EndTime = endTime;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateOnlineDetails(string title, string? description, DateTimeOffset startTime,
            DateTimeOffset endTime, string? externalEventId, string? reminderJobId, string meetingUrl)
        {
            UpdateDetails(title, description, startTime, endTime, externalEventId, reminderJobId, meetingUrl, null, true);
        }

        public void UpdateOfflineDetails(string title, string? description, DateTimeOffset startTime,
            DateTimeOffset endTime, string? externalEventId, string? reminderJobId, string location)
        {
            UpdateDetails(title, description, startTime, endTime, externalEventId, reminderJobId, null, location, false);
        }

        public void MarkAsCompleted()
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.CannotMarkAsCompletedDeletedSession)]);

            if (Status != SessionStatus.Scheduled)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.OnlyScheduledSessionCanBeCompleted)]);

            Status = SessionStatus.Completed;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void MarkAsCancelled()
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.CannotMarkAsCancelledDeletedSession)]);

            if (Status != SessionStatus.Scheduled)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.OnlyScheduledSessionCanBeCancelled)]);

            Status = SessionStatus.Cancelled;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Delete(Guid deletedBy)
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.IsAlreadyDeleted)]);

            if (Status != SessionStatus.Scheduled)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.OnlyScheduledSessionCanBeDeleted)]);

            if (deletedBy == Guid.Empty)
                throw new BusinessRuleException([new DomainError(DomainErrors.Session.DeletedByIsRequired)]);

            IsDeleted = true;
            DeletedBy = deletedBy;
            DeletedAt = DateTimeOffset.UtcNow;
        }

        private void SetTitle(string title)
        {
            Title = title.Trim();
        }

        private void SetDescription(string? description)
        {
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        }

        private void SetExternalEventId(string? externaleventId)
        {
            ExternalEventId = string.IsNullOrWhiteSpace(externaleventId) ? null : externaleventId.Trim();
        }

        private void SetReminderJobId(string? reminderJobId)
        {
            ReminderJobId = string.IsNullOrWhiteSpace(reminderJobId) ? null : reminderJobId.Trim();
        }

        private void SetMeetingUrl(string? meetingUrl)
        {
            MeetingUrl = string.IsNullOrWhiteSpace(meetingUrl) ? null : meetingUrl.Trim();
        }

        private void SetLocation(string? location)
        {
            Location = string.IsNullOrWhiteSpace(location) ? null : location.Trim();
        }

        private static List<DomainError> ValidateConsultantId(Guid consultantId)
        {
            List<DomainError> errors = [];

            if (consultantId == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.Session.ConsultantIdIsRequired));

            return errors;
        }

        private static List<DomainError> ValidateProposalId(Guid proposalId)
        {
            List<DomainError> errors = [];

            if (proposalId == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.Session.ProposalIdIsRequired));

            return errors;
        }

        private static List<DomainError> ValidateTitle(string title)
        {
            List<DomainError> errors = [];

            if(string.IsNullOrWhiteSpace(title))
                errors.Add(new DomainError(DomainErrors.Session.TitleIsRequired));
            else if(title.Trim().Length > TitleMaxLength)
                errors.Add(new DomainError(DomainErrors.Session.TitleIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateDescription(string? description)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > DescriptionMaxLength)
                errors.Add(new DomainError(DomainErrors.Session.DescriptionIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateTimeRange(DateTimeOffset startTime, DateTimeOffset endTime)
        {
            List<DomainError> errors = [];

            if (startTime == default)
                errors.Add(new DomainError(DomainErrors.Session.StartTimeIsInvalid));

            if (endTime == default)
                errors.Add(new DomainError(DomainErrors.Session.EndTimeIsInvalid));

            if (errors.Count == 0 && startTime >= endTime)
                errors.Add(new DomainError(DomainErrors.Session.TimeRangeIsInvalid));

            return errors;
        }

        private static List<DomainError> ValidateSessionMode(bool isOnline, string? meetingUrl, string? location)
        {
            List<DomainError> errors = [];

            if (isOnline)
            {
                if (string.IsNullOrWhiteSpace(meetingUrl))
                    errors.Add(new DomainError(DomainErrors.Session.MeetingUrlIsRequired));
                else if (!Uri.TryCreate(meetingUrl.Trim(), UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                    errors.Add(new DomainError(DomainErrors.Session.MeetingUrlIsInvalid));
                else if (meetingUrl.Trim().Length > MeetingUrlMaxLength)
                    errors.Add(new DomainError(DomainErrors.Session.MeetingUrlIsTooLong));

                if (!string.IsNullOrWhiteSpace(location))
                    errors.Add(new DomainError(DomainErrors.Session.LocationMustBeEmpty));
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(meetingUrl))
                    errors.Add(new DomainError(DomainErrors.Session.MeetingUrlMustBeEmpty));

                if (string.IsNullOrWhiteSpace(location))
                    errors.Add(new DomainError(DomainErrors.Session.LocationIsRequired));
                else if (location.Trim().Length > LocationMaxLength)
                    errors.Add(new DomainError(DomainErrors.Session.LocationIsTooLong));

            }

            return errors;
        }

        private static List<DomainError> ValidateExternalEventId(string? externalEventId)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(externalEventId) && externalEventId.Trim().Length > ExternalEventIdMaxLength)
                errors.Add(new DomainError(DomainErrors.Session.ExternalEventIdIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateReminderJobId(string? reminderJobId)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(reminderJobId) && reminderJobId.Trim().Length > ReminderJobIdMaxLength)
                errors.Add(new DomainError(DomainErrors.Session.ReminderJobIdIsTooLong));

            return errors;
        }

       
        public Guid Id { get; private set; }

        public Guid ConsultantId { get; private set; }

        public Guid ProposalId { get; private set; }

        public string Title { get; private set; } = default!;

        public string? Description { get; private set; }

        public DateTimeOffset StartTime { get; private set; }

        public DateTimeOffset EndTime { get; private set; }

        public SessionStatus Status { get; private set; }

        public string? ExternalEventId { get; private set; }

        public string? ReminderJobId { get; private set; }

        public string? MeetingUrl { get; private set; }

        public string? Location { get; private set; }

        public bool IsOnline { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public bool IsDeleted { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid? DeletedBy { get; private set; }

        public byte[] RowVersion { get; private set; } = default!;


        /* Navigtion properties */

        private readonly List<SessionMaterial> _sessionMaterials = [];

        public Users.User Consultant { get; private set; } = default!;

        public Proposal Proposal { get; private set; } = default!;

        public Users.User? DeletedByUser { get; private set; }

        public IReadOnlyCollection<SessionMaterial> SessionMaterials => _sessionMaterials;

    }
}
