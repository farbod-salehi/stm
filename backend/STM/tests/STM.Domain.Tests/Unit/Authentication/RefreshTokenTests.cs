using STM.Domain.Entities.Authentication;
using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Tests.Unit.Authentication
{
    public class RefreshTokenTests
    {
        [InlineData("8.8.8.8", "valid-user-agent")]
        [InlineData("2001:db8::1", "valid-user-agent")]
        [InlineData(null, null)]
        [Theory]
        public void Refresh_token_must_be_created_and_returned_with_valid_inputs(string? ipAddress, string? userAgent)
        {
            // Arrange
            var userId = Guid.NewGuid();
            var tokenHash = "valid-token-hash";
            var expiresAt = DateTimeOffset.UtcNow.AddDays(30);
            var deviceId = "valid-device-id";

            var beforeCreationTime = DateTimeOffset.UtcNow;

            // Act
            RefreshToken refreshToken = new(userId, tokenHash, expiresAt, deviceId, ipAddress, userAgent);

            var afterCreationTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.NotEqual(Guid.Empty, refreshToken.Id);
            Assert.Equal(userId, refreshToken.UserId);
            Assert.Equal(tokenHash, refreshToken.TokenHash);
            Assert.Equal(expiresAt, refreshToken.ExpiresAt);
            Assert.Equal(deviceId, refreshToken.DeviceId);
            Assert.Equal(ipAddress, refreshToken.IpAddress);
            Assert.Equal(userAgent, refreshToken.UserAgent);
            Assert.InRange(refreshToken.CreatedAt, beforeCreationTime, afterCreationTime);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_ip_address_must_be_saved_as_null_for_creation(string? ipAddress)
        {
            // Act
            RefreshToken refreshToken = CreateRefreshToken(ipAddress: ipAddress);

            // Assert
            Assert.Null(refreshToken.IpAddress);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_user_agent_must_be_saved_as_null_for_creation(string? userAgent)
        {
            // Act
            RefreshToken refreshToken = CreateRefreshToken(userAgent: userAgent);

            // Assert
            Assert.Null(refreshToken.UserAgent);
        }

        [Fact]
        public void Token_hash_must_be_trimmed_for_creation()
        {
            // Arrange
            var tokenHash = " valid-token-hash ";

            // Act
            RefreshToken refreshToken = CreateRefreshToken(tokenHash: tokenHash);

            // Assert
            Assert.Equal("valid-token-hash", refreshToken.TokenHash);
        }

        [Fact]
        public void Device_id_must_be_trimmed_for_creation()
        {
            // Arrange
            var deviceId = " valid-device-id ";

            // Act
            RefreshToken refreshToken = CreateRefreshToken(deviceId: deviceId);

            // Assert
            Assert.Equal("valid-device-id", refreshToken.DeviceId);
        }

        [Fact]
        public void Ip_address_must_be_trimmed_for_creation()
        {
            // Arrange
            var ipAddress = " 8.8.8.8 ";

            // Act
            RefreshToken refreshToken = CreateRefreshToken(ipAddress: ipAddress);

            // Assert
            Assert.Equal("8.8.8.8", refreshToken.IpAddress);
        }

        [Fact]
        public void User_agent_must_be_trimmed_for_creation()
        {
            // Arrange
            var userAgent = " valid-user-agent ";

            // Act
            RefreshToken refreshToken = CreateRefreshToken(userAgent: userAgent);

            // Assert
            Assert.Equal("valid-user-agent", refreshToken.UserAgent);
        }

        [Fact]
        public void User_id_is_required_for_creation()
        {
            // Arrange
            var userId = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(userId: userId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.UserIdIsRequired, domainError.Code);
            
        }
       
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Token_hash_is_required_for_creation(string? tokenHash)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(tokenHash: tokenHash!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.TokenHashIsRequired, domainError.Code);

        }

        [Fact]
        public void Token_hash_length_should_not_exceed_256_characters_for_creation()
        {
            // Arrange
            var tokenHash = new string('A', 257);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(tokenHash: tokenHash!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.TokenHashIsTooLong, domainError.Code);

        }

        [Fact]
        public void Expires_at_should_be_in_the_future_for_creation()
        {
            // Arrange
            var expiresAt = DateTimeOffset.UtcNow.AddHours(-1);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(expiresAt: expiresAt));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.ExpiresAtIsInvalid, domainError.Code);

        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Device_id_is_required_for_creation(string? deviceId)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(deviceId: deviceId!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.DeviceIdIsRequired, domainError.Code);

        }

        [Fact]
        public void Device_id_length_should_not_exceed_64_characters_for_creation()
        {
            // Arrange
            var deviceId = new string('A', 65);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(deviceId: deviceId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.DeviceIdIsTooLong, domainError.Code);

        }

        [Fact]
        public void Ip_address_length_should_not_exceed_64_characters_for_creation()
        {
            // Arrange
            var ipAddress = new string('A', 65);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(ipAddress: ipAddress));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.IpAddressIsTooLong, domainError.Code);

        }

        [Fact]
        public void Ip_address_must_be_valid_for_creation()
        {
            // Arrange
            var ipAddress = "192.168.1.1.1";

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(ipAddress: ipAddress));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.IpAddressIsInvalid, domainError.Code);

        }


        [Fact]
        public void User_agent_length_should_not_exceed_256_characters_for_creation()
        {
            // Arrange
            var userAgent = new string('A', 257);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateRefreshToken(userAgent: userAgent));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.RefreshToken.UserAgentIsTooLong, domainError.Code);

        }


        public static RefreshToken CreateRefreshToken(Guid? userId = null, string tokenHash = "valid-token-hash", DateTimeOffset? expiresAt = null, string deviceId = "valid-device-id", string? ipAddress = "8.8.8.8", string? userAgent = "valid-user-agent")
        {
            return new(userId ?? Guid.NewGuid(), tokenHash, expiresAt ?? DateTimeOffset.UtcNow.AddDays(30), deviceId, ipAddress, userAgent);
        }
    }
}
