using STM.Domain.Entities.Users;
using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Tests.Unit.Users
{
    public class UserSessionTests
    {
        [InlineData("device name")]
        [InlineData(null)]
        [Theory]
        public void User_session_must_be_created_and_returned_with_valid_inputs(string? deviceName)
        {
            // Arrange
            var userId = Guid.NewGuid();
            var deviceId = "valid-device-id";

            var beforeCreationTime = DateTimeOffset.UtcNow;

            // Act
            UserSession userSession = new(userId, deviceId, deviceName);

            var afterCreationTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.NotEqual(Guid.Empty, userSession.Id);
            Assert.Equal(userId, userSession.UserId);
            Assert.Equal(deviceId, userSession.DeviceId);
            Assert.Equal(deviceName, userSession.DeviceName);
            Assert.InRange(userSession.CreatedAt, beforeCreationTime, afterCreationTime);
            Assert.InRange(userSession.LastActivityAt, beforeCreationTime, afterCreationTime);
            Assert.True(userSession.IsActive);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_device_name_must_be_saved_as_null_for_creation(string? deviceName)
        {
            // Act
            UserSession userSession = CreateUserSession(deviceName: deviceName);

            // Assert
            Assert.Null(userSession.DeviceName);
        }

        [Fact]
        public void Device_id_must_be_trimmed_for_creation()
        {
            // Arrange
            var deviceId = " valid-device-id ";

            // Act
            UserSession userSession = CreateUserSession(deviceId: deviceId);

            // Assert
            Assert.Equal("valid-device-id", userSession.DeviceId);
        }

        [Fact]
        public void Device_name_must_be_trimmed_for_creation()
        {
            // Arrange
            var deviceName = " device name ";

            // Act
            UserSession userSession = CreateUserSession(deviceName: deviceName);

            // Assert
            Assert.Equal("device name", userSession.DeviceName);
        }

        [Fact]
        public void Active_user_session_can_be_deactivated()
        {
            // Arrange
            UserSession userSession = CreateUserSession();

            // Act
            userSession.Deactivate();

            // Assert
            Assert.False(userSession.IsActive);
        }

        [Fact]
        public void Inactive_user_session_cannot_be_deactivated_again()
        {
            // Arrange
            UserSession userSession = CreateUserSession();

            userSession.Deactivate();

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => userSession.Deactivate() );

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.IsAlreadyInactive, domainError.Code);
        }

        [Fact]
        public void Last_activity_at_can_be_updated_for_active_session()
        {
            // Arrange
            UserSession userSession = CreateUserSession();

            var newActivityAt = userSession.LastActivityAt.AddMinutes(5);

            // Act
            userSession.SetLastActivityAt(newActivityAt);

            // Assert
            Assert.Equal(newActivityAt, userSession.LastActivityAt);
        }

        [Fact]
        public void Set_last_activity_at_for_an_inactive_user_session_must_throw_an_exception()
        {
            // Arrange
            UserSession userSession = CreateUserSession();

            var lastActivityAt = userSession.LastActivityAt;

            userSession.Deactivate();

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => userSession.SetLastActivityAt(DateTimeOffset.UtcNow));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.InactiveSessionDoesNotHaveActivity, domainError.Code);
            Assert.Equal(lastActivityAt, userSession.LastActivityAt);
        }

        [Fact]
        public void Last_activity_at_cannot_be_before_created_at()
        {
            // Arrange
            UserSession userSession = CreateUserSession();

            var lastActivityAt = userSession.LastActivityAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => userSession.SetLastActivityAt(DateTimeOffset.UtcNow.AddDays(-1)));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.LastActivityAtIsInvalid, domainError.Code);
            Assert.Equal(lastActivityAt, userSession.LastActivityAt);
        }
        [Fact]
        public void Last_activity_at_value_cannot_be_before_previous_value()
        {
            // Arrange
            UserSession userSession = CreateUserSession();

            var lastActivityAt = userSession.LastActivityAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => userSession.SetLastActivityAt(lastActivityAt.AddMinutes(-1)));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.LastActivityAtIsInvalid, domainError.Code);
            Assert.Equal(lastActivityAt, userSession.LastActivityAt);
        }

        [Fact]
        public void User_id_is_required_for_creation()
        {
            // Arrange
            var userId = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateUserSession(userId: userId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.UserIdIsRequired, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Device_id_is_required_for_creation(string? deviceId)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateUserSession(deviceId: deviceId!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.DeviceIdIsRequired, domainError.Code);
        }

        [Fact]
        public void Device_id_should_not_exceed_64_characters_for_creation()
        {
            // Arrange
            var deviceId = new string('A', 65);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateUserSession(deviceId: deviceId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.DeviceIdIsTooLong, domainError.Code);
        }

        [Fact]
        public void Device_name_should_not_exceed_128_characters_for_creation()
        {
            // Arrange
            var deviceName = new string('A', 129);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateUserSession(deviceName: deviceName));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.UserSession.DeviceNameIsTooLong, domainError.Code);
        }

        [Fact]
        public void All_validation_errors_should_be_returned()
        {

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateUserSession(userId: Guid.Empty, deviceId: " ", deviceName: new string('A', 129)));

            Assert.Equal(3, exception.Errors.Count);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.UserSession.UserIdIsRequired);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.UserSession.DeviceIdIsRequired);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.UserSession.DeviceNameIsTooLong);

        }

        public static UserSession CreateUserSession(Guid? userId = null, string deviceId = "valid-device-id", string? deviceName = "device name")
        {
            return new(userId ?? Guid.NewGuid(), deviceId, deviceName);
        }
    }
}
