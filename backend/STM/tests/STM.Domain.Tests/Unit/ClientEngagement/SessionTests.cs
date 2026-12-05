using STM.Domain.Entities.ClientEngagement;
using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Tests.Unit.ClientEngagement
{
    public class SessionTests
    {
        #region Creation Online Session

        [InlineData("session description", "valid-external-event-id", "valid-reminder-job-id")]
        [InlineData(null, null, null)]
        [Theory]
        public void Online_session_must_be_created_and_returned_with_valid_inputs(string? description, string? externalEventId, string? reminderJobId)
        {
            // Arrange
            var consultantId = Guid.NewGuid();
            var proposalId = Guid.NewGuid();
            var title = "session title";
            var startTime = DateTimeOffset.UtcNow.AddDays(2);
            var endTime = DateTimeOffset.UtcNow.AddDays(2).AddHours(2);
            var meetingUrl = "https://onlinesession.com";

            var beforeCreationTime = DateTimeOffset.UtcNow;

            // Act
            var session = Session.CreateOnlineSession(consultantId, proposalId, title, description, startTime, endTime, externalEventId, reminderJobId, meetingUrl);

            var afterCreationTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.NotEqual(Guid.Empty, session.Id);
            Assert.Equal(consultantId, session.ConsultantId);
            Assert.Equal(proposalId, session.ProposalId);
            Assert.Equal(title, session.Title);
            Assert.Equal(startTime, session.StartTime);
            Assert.Equal(endTime, session.EndTime);
            Assert.Equal(meetingUrl, session.MeetingUrl);
            Assert.Equal(description, session.Description);
            Assert.Equal(externalEventId, session.ExternalEventId);
            Assert.Equal(reminderJobId, session.ReminderJobId);
            Assert.Null(session.Location);
            Assert.Equal(SessionStatus.Scheduled, session.Status);
            Assert.True(session.IsOnline);
            Assert.InRange(session.CreatedAt, beforeCreationTime, afterCreationTime);
            Assert.Null(session.UpdatedAt);
            Assert.False(session.IsDeleted);
            Assert.Null(session.DeletedAt);
            Assert.Null(session.DeletedBy);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_creation_online(string? description)
        {
            // Act
            Session session = CreateOnlineSession(description: description);

            // Assert
            Assert.Null(session.Description);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_external_event_id_must_be_saved_as_null_for_creation_online(string? externalEventId)
        {
            // Act
            Session session = CreateOnlineSession(externalEventId: externalEventId);

            // Assert
            Assert.Null(session.ExternalEventId);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_reminder_job_id_must_be_saved_as_null_for_creation_online(string? reminderJobId)
        {
            // Act
            Session session = CreateOnlineSession(reminderJobId: reminderJobId);

            // Assert
            Assert.Null(session.ReminderJobId);
        }

        #endregion

        #region Creation Offline Session

        [InlineData("session description", "valid-external-event-id", "valid-reminder-job-id")]
        [InlineData(null, null, null)]
        [Theory]
        public void Offline_session_must_be_created_and_returned_with_valid_inputs(string? description, string? externalEventId, string? reminderJobId)
        {
            // Arrange
            var consultantId = Guid.NewGuid();
            var proposalId = Guid.NewGuid();
            var title = "session title";
            var startTime = DateTimeOffset.UtcNow.AddDays(2);
            var endTime = DateTimeOffset.UtcNow.AddDays(2).AddHours(2);
            var location = "session location";

            var beforeCreationTime = DateTimeOffset.UtcNow;

            // Act
            var session = Session.CreateOfflineSession(consultantId, proposalId, title, description, startTime, endTime, externalEventId, reminderJobId, location);

            var afterCreationTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.NotEqual(Guid.Empty, session.Id);
            Assert.Equal(consultantId, session.ConsultantId);
            Assert.Equal(proposalId, session.ProposalId);
            Assert.Equal(title, session.Title);
            Assert.Equal(startTime, session.StartTime);
            Assert.Equal(endTime, session.EndTime);
            Assert.Equal(location, session.Location);
            Assert.Equal(description, session.Description);
            Assert.Equal(externalEventId, session.ExternalEventId);
            Assert.Equal(reminderJobId, session.ReminderJobId);
            Assert.Null(session.MeetingUrl);
            Assert.Equal(SessionStatus.Scheduled, session.Status);
            Assert.False(session.IsOnline);
            Assert.InRange(session.CreatedAt, beforeCreationTime, afterCreationTime);
            Assert.Null(session.UpdatedAt);
            Assert.False(session.IsDeleted);
            Assert.Null(session.DeletedAt);
            Assert.Null(session.DeletedBy);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_creation_offline(string? description)
        {
            // Act
            Session session = CreateOfflineSession(description: description);

            // Assert
            Assert.Null(session.Description);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_external_event_id_must_be_saved_as_null_for_creation_offline(string? externalEventId)
        {
            // Act
            Session session = CreateOfflineSession(externalEventId: externalEventId);

            // Assert
            Assert.Null(session.ExternalEventId);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_reminder_job_id_must_be_saved_as_null_for_creation_offline(string? reminderJobId)
        {
            // Act
            Session session = CreateOfflineSession(reminderJobId: reminderJobId);

            // Assert
            Assert.Null(session.ReminderJobId);
        }

        #endregion

        #region Validations

        [Fact]
        public void Consultant_id_is_required_for_creation()
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(consultantId: Guid.Empty));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.ConsultantIdIsRequired, domainError.Code);
        }

        [Fact]
        public void Proposal_id_is_required_for_creation()
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(proposalId: Guid.Empty));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.ProposalIdIsRequired, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_creation(string? title)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(title: title!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.TitleIsRequired, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_update(string? newTitle)
        {
            // Arrange
            var session = CreateOfflineSession();

            var title = session.Title;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(newTitle!, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.TitleIsRequired, domainError.Code);
            Assert.Equal(title, session.Title);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void Title_length_should_not_exceed_200_characters_for_creation()
        {
            // Arrange
            var title = new string('A', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(title: title));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.TitleIsTooLong, domainError.Code);
        }

        [Fact]
        public void Title_length_should_not_exceed_200_characters_for_update()
        {
            // Arrange
            var session = CreateOfflineSession();

            var title = session.Title;

            var newTitle = new string('A', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(newTitle, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.TitleIsTooLong, domainError.Code);
            Assert.Equal(title, session.Title);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void Description_length_should_not_exceed_5000_characters_for_creation()
        {
            // Arrange
            var description = new string('A', 5001);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(description: description));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.DescriptionIsTooLong, domainError.Code);
        }

        [Fact]
        public void Description_length_should_not_exceed_5000_characters_for_update()
        {
            // Arrange
            var session = CreateOfflineSession();

            var description = session.Description;

            var newDescription = new string('A', 5001);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, newDescription, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.DescriptionIsTooLong, domainError.Code);
            Assert.Equal(description, session.Description);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void Start_time_should_not_be_default_for_creation()
        {
            // Arrange
            DateTimeOffset startTime = default;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(startTime: startTime));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.StartTimeIsInvalid, domainError.Code);
        }

        [Fact]
        public void Start_time_should_not_be_default_for_update()
        {
            // Arrange
            var session = CreateOfflineSession();

            var startTime = session.StartTime;

            DateTimeOffset newStartTime = default;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, session.Description, newStartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.StartTimeIsInvalid, domainError.Code);
            Assert.Equal(startTime, session.StartTime);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void End_time_should_not_be_default_for_creation()
        {
            // Arrange
            DateTimeOffset endTime = default;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(endTime: endTime));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.EndTimeIsInvalid, domainError.Code);
        }

        [Fact]
        public void End_time_should_not_be_default_for_update()
        {
            // Arrange
            var session = CreateOfflineSession();

            var endTime = session.EndTime;

            DateTimeOffset newEndTime = default;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, newEndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.EndTimeIsInvalid, domainError.Code);
            Assert.Equal(endTime, session.EndTime);
            Assert.Null(session.UpdatedAt);
        }

        [MemberData(nameof(InvalidTimeRanges))]
        [Theory]
        public void Start_time_must_be_before_end_time_for_creation(DateTimeOffset startTime, DateTimeOffset endTime)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(startTime: startTime, endTime: endTime));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.TimeRangeIsInvalid, domainError.Code);
        }

        [MemberData(nameof(InvalidTimeRanges))]
        [Theory]
        public void Start_time_must_be_before_end_time_for_update(DateTimeOffset newStartTime, DateTimeOffset newEndTime)
        {
            // Arrange
            var session = CreateOfflineSession();

            var startTime = session.StartTime;
            var endTime = session.EndTime;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, session.Description, newStartTime, newEndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.TimeRangeIsInvalid, domainError.Code);
            Assert.Equal(startTime, session.StartTime);
            Assert.Equal(endTime, session.EndTime);
            Assert.Null(session.UpdatedAt);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Meeting_url_is_required_for_online_session_creation(string? meetingUrl)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(meetingUrl: meetingUrl!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.MeetingUrlIsRequired, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Meeting_url_is_required_for_online_session_update(string? newMeetingUrl)
        {
            // Arrange
            var session = CreateOnlineSession();

            var meetingUrl = session.MeetingUrl;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOnlineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, newMeetingUrl!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.MeetingUrlIsRequired, domainError.Code);
            Assert.Equal(meetingUrl, session.MeetingUrl);
            Assert.Null(session.UpdatedAt);
        }

        [InlineData("meeting")]
        [InlineData("example.com")]
        [InlineData("www.example.com")]
        [InlineData("https//example.com")]     
        [InlineData("http://example.com")]     
        [InlineData("ftp://example.com")]
        [Theory]
        public void Meeting_url_must_be_valid_for_online_session_creation(string meetingUrl)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(meetingUrl: meetingUrl));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.MeetingUrlIsInvalid, domainError.Code);
        }

        [InlineData("meeting")]
        [InlineData("example.com")]
        [InlineData("www.example.com")]
        [InlineData("https//example.com")]
        [InlineData("http://example.com")]
        [InlineData("ftp://example.com")]
        [Theory]
        public void Meeting_url_must_be_valid_for_online_session_update(string newMeetingUrl)
        {
            // Arrange
            var session = CreateOnlineSession();

            var meetingUrl = session.MeetingUrl;
            
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOnlineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, newMeetingUrl));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.MeetingUrlIsInvalid, domainError.Code);
            Assert.Equal(meetingUrl, session.MeetingUrl);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void Meeting_url_should_not_exceed_500_characters_for_online_session_creation()
        {
            // Arrange
            var meetingUrl = $"https://onlinemeeting.com?query=${new string('A', 501)}" ;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(meetingUrl: meetingUrl));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.MeetingUrlIsTooLong, domainError.Code);
        }

        [Fact]
        public void Meeting_url_should_not_exceed_500_characters_for_online_session_update()
        {
            // Arrange
            var session = CreateOnlineSession();

            var meetingUrl = session.MeetingUrl;
            var newMeetingUrl = $"https://onlinemeeting.com?query=${new string('A', 501)}";

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOnlineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, newMeetingUrl));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.MeetingUrlIsTooLong, domainError.Code);
            Assert.Equal(meetingUrl, session.MeetingUrl);
            Assert.Null(session.UpdatedAt);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Location_is_required_for_offline_session_creation(string? location)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOfflineSession(location: location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.LocationIsRequired, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Location_is_required_for_offline_session_update(string? newLocation)
        {
            // Arrange
            var session = CreateOfflineSession();

            var location = session.Location;
            
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, newLocation!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.LocationIsRequired, domainError.Code);
            Assert.Equal(location, session.Location);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void Location_should_not_exceed_300_characters_for_offline_session_creation()
        {
            // Arrange
            var location = new string('A', 301);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOfflineSession(location: location));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.LocationIsTooLong, domainError.Code);
        }

        [Fact]
        public void Location_should_not_exceed_300_characters_for_offline_session_update()
        {
            // Arrange
            var session = CreateOfflineSession();

            var location = session.Location;
            var newLocation = new string('A', 301);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, newLocation));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.LocationIsTooLong, domainError.Code);
            Assert.Equal(location, session.Location);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void External_event_id_length_should_not_exceed_200_characters_for_creation()
        {
            // Arrange
            var externalEventId = new string('A', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(externalEventId: externalEventId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.ExternalEventIdIsTooLong, domainError.Code);
        }

        [Fact]
        public void External_event_id_length_should_not_exceed_200_characters_for_update()
        {
            // Arrange
            var session = CreateOfflineSession();

            var externalEventId = session.ExternalEventId;
            var newExternalEventId = new string('A', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, newExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.ExternalEventIdIsTooLong, domainError.Code);
            Assert.Equal(externalEventId, session.ExternalEventId);
            Assert.Null(session.UpdatedAt);
        }
        [Fact]
        public void Reminder_job_id_length_should_not_exceed_100_characters_for_creation()
        {
            // Arrange
            var reminderJobId = new string('A', 101);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnlineSession(reminderJobId: reminderJobId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.ReminderJobIdIsTooLong, domainError.Code);
        }

        [Fact]
        public void Reminder_job_id_length_should_not_exceed_100_characters_for_update()
        {
            // Arrange
            var session = CreateOfflineSession();

            var reminderJobId = session.ReminderJobId;
            var newReminderJobId = new string('A', 101);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, newReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.ReminderJobIdIsTooLong, domainError.Code);
            Assert.Equal(reminderJobId, session.ReminderJobId);
            Assert.Null(session.UpdatedAt);
        }


        #endregion

        #region Update Online Session

        [InlineData("new session description", "new-valid-external-event-id", "new-valid-reminder-job-id")]
        [InlineData(null, null, null)]
        [Theory]
        public void Online_session_must_be_updated_with_valid_inputs(string? newDescription, string? newExternalEventId, string? newReminderJobId)
        {
            // Arrange
            Session session = CreateOnlineSession();

            var consultantId = session.ConsultantId;
            var proposalId = session.ProposalId;
            var createdAt = session.CreatedAt;

            var newTitle = "new session title"; 
            var newStartTime = DateTimeOffset.UtcNow.AddDays(7);
            var newEndTime = DateTimeOffset.UtcNow.AddDays(7).AddHours(1.5);
            var newMeetingUrl = "https://new.onlinesession.com";

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            session.UpdateOnlineDetails(newTitle, newDescription, newStartTime, newEndTime, newExternalEventId, newReminderJobId, newMeetingUrl);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(consultantId, session.ConsultantId);
            Assert.Equal(proposalId, session.ProposalId);
            Assert.Equal(createdAt, session.CreatedAt);
            Assert.Equal(newTitle, session.Title);
            Assert.Equal(newDescription, session.Description);
            Assert.Equal(newStartTime, session.StartTime);
            Assert.Equal(newEndTime, session.EndTime);
            Assert.Equal(newExternalEventId, session.ExternalEventId);
            Assert.Equal(newReminderJobId, session.ReminderJobId);
            Assert.Equal(newMeetingUrl, session.MeetingUrl);
            Assert.Null(session.Location);
            Assert.NotNull(session.UpdatedAt);
            Assert.InRange(session.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
            Assert.True(session.IsOnline);
            Assert.False(session.IsDeleted);
            Assert.Null(session.DeletedAt);
            Assert.Null(session.DeletedBy);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_update_online(string? newDescription)
        {
            // Arrange
            Session session = CreateOnlineSession();

            // Act
            session.UpdateOnlineDetails(session.Title, newDescription, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.MeetingUrl!);

            // Assert
            Assert.Null(session.Description);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_external_event_id_must_be_saved_as_null_for_update_online(string? newExternalEventId)
        {
            // Arrange
            Session session = CreateOnlineSession();

            // Act
            session.UpdateOnlineDetails(session.Title, session.Description, session.StartTime, session.EndTime, newExternalEventId, session.ReminderJobId, session.MeetingUrl!);

            // Assert
            Assert.Null(session.ExternalEventId);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_reminder_job_id_must_be_saved_as_null_for_update_online(string? newReminderJobId)
        {
            // Arrange
            Session session = CreateOnlineSession();

            // Act
            session.UpdateOnlineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, newReminderJobId, session.MeetingUrl!);

            // Assert
            Assert.Null(session.ReminderJobId);
        }


        #endregion

        #region Update Offline Session

        [InlineData("new session description", "new-valid-external-event-id", "new-valid-reminder-job-id")]
        [InlineData(null, null, null)]
        [Theory]
        public void Offline_session_must_be_updated_with_valid_inputs(string? newDescription, string? newExternalEventId, string? newReminderJobId)
        {
            // Arrange
            Session session = CreateOfflineSession();

            var consultantId = session.ConsultantId;
            var proposalId = session.ProposalId;
            var createdAt = session.CreatedAt;

            var newTitle = "new session title";
            var newStartTime = DateTimeOffset.UtcNow.AddDays(7);
            var newEndTime = DateTimeOffset.UtcNow.AddDays(7).AddHours(1.5);
            var newLocation = "new session location";

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            session.UpdateOfflineDetails(newTitle, newDescription, newStartTime, newEndTime, newExternalEventId, newReminderJobId, newLocation);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(consultantId, session.ConsultantId);
            Assert.Equal(proposalId, session.ProposalId);
            Assert.Equal(createdAt, session.CreatedAt);
            Assert.Equal(newTitle, session.Title);
            Assert.Equal(newDescription, session.Description);
            Assert.Equal(newStartTime, session.StartTime);
            Assert.Equal(newEndTime, session.EndTime);
            Assert.Equal(newExternalEventId, session.ExternalEventId);
            Assert.Equal(newReminderJobId, session.ReminderJobId);
            Assert.Equal(newLocation, session.Location);
            Assert.Null(session.MeetingUrl);
            Assert.NotNull(session.UpdatedAt);
            Assert.InRange(session.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
            Assert.False(session.IsOnline);
            Assert.False(session.IsDeleted);
            Assert.Null(session.DeletedAt);
            Assert.Null(session.DeletedBy);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_update_offline(string? newDescription)
        {
            // Arrange
            Session session = CreateOfflineSession();

            // Act
            session.UpdateOfflineDetails(session.Title, newDescription, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!);

            // Assert
            Assert.Null(session.Description);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_external_event_id_must_be_saved_as_null_for_update_offline(string? newExternalEventId)
        {
            // Arrange
            Session session = CreateOfflineSession();

            // Act
            session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, newExternalEventId, session.ReminderJobId, session.Location!);

            // Assert
            Assert.Null(session.ExternalEventId);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_reminder_job_id_must_be_saved_as_null_for_update_offline(string? newReminderJobId)
        {
            // Arrange
            Session session = CreateOfflineSession();

            // Act
            session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, newReminderJobId, session.Location!);

            // Assert
            Assert.Null(session.ReminderJobId);
        }

        #endregion

        #region Update Validation

        [Fact]
        public void Update_a_deleted_session_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOnlineSession();

            var title = session.Title;

            session.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOnlineDetails("new session title", session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.MeetingUrl!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.CannotUpdateDeletedSession, domainError.Code);
            Assert.Equal(title, session.Title);
            Assert.Null(session.UpdatedAt);
        }

        [Fact]
        public void Update_when_session_is_completed_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var title = session.Title;
            
            session.MarkAsCompleted();

            var updatedAt = session.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails("new session title", session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.OnlyScheduledSessionCanBeUpdated, domainError.Code);
            Assert.Equal(title, session.Title);
            Assert.Equal(updatedAt, session.UpdatedAt);
        }

        [Fact]
        public void Update_when_session_is_cancelled_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var title = session.Title;       

            session.MarkAsCancelled();

            var updatedAt = session.UpdatedAt;


            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails("new session title", session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.OnlyScheduledSessionCanBeUpdated, domainError.Code);
            Assert.Equal(title, session.Title);
            Assert.Equal(updatedAt, session.UpdatedAt);
        }

        [Fact]
        public void Update_online_session_as_offline_session_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOnlineSession();

            var title = session.Title;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOfflineDetails("new session title", session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.SessionModeCannotBeChangedAfterCreation, domainError.Code);
            Assert.Equal(title, session.Title);
            Assert.Null(session.UpdatedAt);

        }

        [Fact]
        public void Update_offline_session_as_online_session_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var title = session.Title;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.UpdateOnlineDetails("new session title", session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.MeetingUrl!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.SessionModeCannotBeChangedAfterCreation, domainError.Code);
            Assert.Equal(title, session.Title);
            Assert.Null(session.UpdatedAt);

        }

        #endregion

        #region Status Updates

        [Fact]
        public void Scheduled_session_can_be_completed()
        {
            // Arrange
            Session session = CreateOnlineSession();

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            session.MarkAsCompleted();

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(SessionStatus.Completed, session.Status);
            Assert.NotNull(session.UpdatedAt);
            Assert.InRange(session.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }

        [Fact]
        public void Scheduled_session_can_be_cancelled()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            session.MarkAsCancelled();

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(SessionStatus.Cancelled, session.Status);
            Assert.NotNull(session.UpdatedAt);
            Assert.InRange(session.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }


        [Fact]
        public void Complete_session_when_it_is_deleted_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOnlineSession();

            session.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.MarkAsCompleted());

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.CannotMarkAsCompletedDeletedSession, domainError.Code);
            Assert.Equal(SessionStatus.Scheduled, session.Status);
            Assert.Null(session.UpdatedAt);

        }

        [Fact]
        public void Cancel_session_when_it_is_deleted_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOfflineSession();

            session.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.MarkAsCancelled());

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.CannotMarkAsCancelledDeletedSession, domainError.Code);
            Assert.Equal(SessionStatus.Scheduled, session.Status);
            Assert.Null(session.UpdatedAt);

        }

        [Fact]
        public void Complete_session_when_it_is_not_scheduled_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOnlineSession();

            session.MarkAsCancelled();

            var updatedAt = session.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.MarkAsCompleted());

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.OnlyScheduledSessionCanBeCompleted, domainError.Code);
            Assert.Equal(SessionStatus.Cancelled, session.Status);
            Assert.Equal(updatedAt, session.UpdatedAt);

        }

        [Fact]
        public void Cancel_session_when_it_is_not_scheduled_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOfflineSession();

            session.MarkAsCompleted();

            var updatedAt = session.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.MarkAsCancelled());

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.OnlyScheduledSessionCanBeCancelled, domainError.Code);
            Assert.Equal(SessionStatus.Completed, session.Status);
            Assert.Equal(updatedAt, session.UpdatedAt);

        }

        #endregion

        #region Delete

        [Fact]
        public void Session_can_be_deleted_in_valid_state()
        {
            // Arrange
            Session session = CreateOnlineSession();

            var deletedBy = Guid.NewGuid();

            var beforeDeleteTime = DateTimeOffset.UtcNow;

            // Act
            session.Delete(deletedBy);

            var afterDeleteTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.True(session.IsDeleted);
            Assert.Equal(deletedBy, session.DeletedBy);
            Assert.NotNull(session.DeletedAt);
            Assert.InRange(session.DeletedAt ?? default, beforeDeleteTime, afterDeleteTime);
        }

        [Fact]
        public void Delete_session_when_it_is_deleted_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var deletedBy = Guid.NewGuid();

            session.Delete(deletedBy);

            var deletedAt = session.DeletedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.Delete(Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.IsAlreadyDeleted, domainError.Code);
            Assert.Equal(deletedBy, session.DeletedBy);
            Assert.Equal(deletedAt, session.DeletedAt);
        }

        [Fact]
        public void Delete_session_when_it_is_not_scheduled_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOnlineSession();

            session.MarkAsCompleted();

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.Delete(Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.OnlyScheduledSessionCanBeDeleted, domainError.Code);
            Assert.False(session.IsDeleted);
            Assert.Null(session.DeletedBy);
            Assert.Null(session.DeletedAt);
        }

        [Fact]
        public void Delete_session_when_deletedby_is_empty_must_throw_an_exception()
        {
            // Arrange
            Session session = CreateOfflineSession();

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => session.Delete(Guid.Empty));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Session.DeletedByIsRequired, domainError.Code);
            Assert.False(session.IsDeleted);
            Assert.Null(session.DeletedBy);
            Assert.Null(session.DeletedAt);
        }

        #endregion

        #region Trim Values

        [Fact]
        public void Title_must_be_trimmed_for_creation()
        {
            // Arrange
            var title = " session title ";

            // Act
            Session session = CreateOfflineSession(title: title);

            // Assert
            Assert.Equal("session title", session.Title);
        }

        [Fact]
        public void Title_must_be_trimmed_for_update()
        {
            // Arrange
            Session session = CreateOnlineSession();

            var newTitle = " new session title ";

            // Act
            session.UpdateOnlineDetails(newTitle, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.MeetingUrl!);

            // Assert
            Assert.Equal("new session title", session.Title);
        }

        [Fact]
        public void Description_must_be_trimmed_for_creation()
        {
            // Arrange
            var description = " session description ";

            // Act
            Session session = CreateOnlineSession(description: description);

            // Assert
            Assert.Equal("session description", session.Description);
        }

        [Fact]
        public void Description_must_be_trimmed_for_update()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var newDescription = " new session description ";

            // Act
            session.UpdateOfflineDetails(session.Title, newDescription, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, session.Location!);

            // Assert
            Assert.Equal("new session description", session.Description);
        }

        [Fact]
        public void External_event_id_must_be_trimmed_for_creation()
        {
            // Arrange
            var externalEventId = " valid-external-event-id ";

            // Act
            Session session = CreateOnlineSession(externalEventId: externalEventId);

            // Assert
            Assert.Equal("valid-external-event-id", session.ExternalEventId);
        }

        [Fact]
        public void External_event_id_must_be_trimmed_for_update()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var newExternalEventId = " new-valid-external-event-id ";

            // Act
            session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, newExternalEventId, session.ReminderJobId, session.Location!);

            // Assert
            Assert.Equal("new-valid-external-event-id", session.ExternalEventId);
        }

        [Fact]
        public void Reminder_job_id_must_be_trimmed_for_creation()
        {
            // Arrange
            var reminderJobId = " valid-reminder-job-id ";

            // Act
            Session session = CreateOnlineSession(reminderJobId: reminderJobId);

            // Assert
            Assert.Equal("valid-reminder-job-id", session.ReminderJobId);
        }

        [Fact]
        public void Reminder_job_id_must_be_trimmed_for_update()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var newReminderJobId = " new-Reminder-job-id ";

            // Act
            session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, newReminderJobId, session.Location!);

            // Assert
            Assert.Equal("new-Reminder-job-id", session.ReminderJobId);
        }

        [Fact]
        public void Meeting_url_must_be_trimmed_for_creation()
        {
            // Arrange
            var meetingUrl = " https://onlinemeeting.com ";

            // Act
            Session session = CreateOnlineSession(meetingUrl: meetingUrl);

            // Assert
            Assert.Equal("https://onlinemeeting.com", session.MeetingUrl);
        }

        [Fact]
        public void Meeting_url_must_be_trimmed_for_update()
        {
            // Arrange
            Session session = CreateOnlineSession();

            var newMeetingUrl = " https://new.onlinemeeting.com ";

            // Act
            session.UpdateOnlineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, newMeetingUrl);

            // Assert
            Assert.Equal("https://new.onlinemeeting.com", session.MeetingUrl);
        }

        [Fact]
        public void Location_must_be_trimmed_for_creation()
        {
            // Arrange
            var location = " session location ";

            // Act
            Session session = CreateOfflineSession(location: location);

            // Assert
            Assert.Equal("session location", session.Location);
        }

        [Fact]
        public void Location_must_be_trimmed_for_update()
        {
            // Arrange
            Session session = CreateOfflineSession();

            var newLocation = " new session location ";

            // Act
            session.UpdateOfflineDetails(session.Title, session.Description, session.StartTime, session.EndTime, session.ExternalEventId, session.ReminderJobId, newLocation);

            // Assert
            Assert.Equal("new session location", session.Location);
        }

        #endregion

        public static Session CreateOnlineSession(Guid? consultantId = null, Guid? proposalId = null, string title = "session title", string? description = "session description", DateTimeOffset? startTime = null,
            DateTimeOffset? endTime = null, string? externalEventId = "valid-external-event-id",
            string? reminderJobId = "valid-reminder-job-id", string meetingUrl = "https://onlinesession.com")
        {
            return Session.CreateOnlineSession(consultantId ?? Guid.NewGuid(), proposalId ?? Guid.NewGuid(), title, description,
                startTime ?? DateTimeOffset.UtcNow.AddDays(2), endTime ?? DateTimeOffset.UtcNow.AddDays(2).AddHours(2),
                externalEventId, reminderJobId, meetingUrl);
        }

        public static Session CreateOfflineSession(Guid? consultantId = null, Guid? proposalId = null, string title = "session title", string? description = "session description", DateTimeOffset? startTime = null,
            DateTimeOffset? endTime = null, string? externalEventId = "valid-external-event-id",
            string? reminderJobId = "valid-reminder-job-id", string location = "session location")
        {
            return Session.CreateOfflineSession(consultantId ?? Guid.NewGuid(), proposalId ?? Guid.NewGuid(), title, description,
                startTime ?? DateTimeOffset.UtcNow.AddDays(2), endTime ?? DateTimeOffset.UtcNow.AddDays(2).AddHours(2),
                externalEventId, reminderJobId, location);
        }

        
        public static TheoryData<DateTimeOffset, DateTimeOffset> InvalidTimeRanges => new()
        {
            // Same time
            {
                new DateTimeOffset(2026, 11, 29, 10, 30, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 11, 29, 10, 30, 0, TimeSpan.Zero)
            },

            // Start after end
            {
                new DateTimeOffset(2026, 11, 29, 10, 31, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 11, 29, 10, 30, 0, TimeSpan.Zero)
            },
        };

        
    }
}
