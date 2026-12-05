using STM.Domain.Entities.Authentication;
using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Tests.Unit.Authentication
{
    public class OtpTests
    {
        [MemberData(nameof(ValidUserIds))]
        [Theory]
        public void Otp_must_be_created_and_returned_with_valid_inputs(Guid? userId)
        {
            // Arrange
            var email = "test@gmail.com";
            var hashedCode = "valid-hashed-code";
            var expiresAt = DateTimeOffset.UtcNow.AddMinutes(5);
            var purpose = OtpPurpose.SignUp;

            // Act
            Otp otp = new(email, userId, hashedCode, expiresAt, purpose);

            // Arrange
            Assert.NotEqual(Guid.Empty, otp.Id);
            Assert.Equal(email, otp.Email);
            Assert.Equal(userId, otp.UserId);
            Assert.Equal(hashedCode, otp.HashedCode);
            Assert.Equal(expiresAt, otp.ExpiresAt);
            Assert.Equal(purpose, otp.Purpose);
            Assert.Equal(0, otp.Attempts);
        }

        [Fact]
        public void Mark_attempt_should_increase_attempts_value()
        {
            // Arrange
            Otp otp = CreateOtp();

            // Act 
            otp.MarkAttempt();

            // Assert
            Assert.Equal(1, otp.Attempts);
        }

        [Fact]
        public void Email_must_be_trimmed_after_creation()
        {
            // Arrange
            var email = " test@gmail.com ";

            // Act
            Otp otp = CreateOtp(email: email);

            // Assert
            Assert.Equal("test@gmail.com", otp.Email);           
        }

        [Fact]
        public void Hashed_code_must_be_trimmed_after_creation()
        {
            // Arrange
            var hashedCode = " valid-hashed-code ";

            // Act
            Otp otp = CreateOtp(hashedCode: hashedCode);

            // Assert
            Assert.Equal("valid-hashed-code", otp.HashedCode);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Email_is_required_for_creation(string? email)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(email: email!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.EmailIsRequired, domainError.Code);
        }

        [Fact]
        public void Email_length_should_not_exceed_256_characters_for_creation()
        {
            // Arrange
            var email = new string('A', 257);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(email: email));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.EmailIsTooLong, domainError.Code);
        }

        [InlineData("test.gmail.com")]
        [InlineData("test@")]
        [InlineData("@gmail.com")]
        [Theory]
        public void Email_must_be_valid_for_creation(string email)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(email: email));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.EmailIsInvalid, domainError.Code);
        }

        [Fact]
        public void User_id_is_required_for_creation()
        {
            // Arrange
            var userId = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(userId: userId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.UserIdIsInvalid, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Hashed_code_is_required_for_creation(string? hashedCode)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(hashedCode: hashedCode!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.HashedCodeIsRequired, domainError.Code);
        }

        [Fact]
        public void Hashed_code_length_should_not_exceed_256_characters_for_creation()
        {
            // Arrange
            var hashedCode = new string('A', 257);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(hashedCode: hashedCode));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.HashedCodeIsTooLong, domainError.Code);
        }

        [MemberData(nameof(InvalidExpiresAt))]
        [Theory]
        public void Expires_at_must_be_in_the_future_for_creation(DateTimeOffset expiresAt)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(expiresAt: expiresAt));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.ExpiresAtIsInvalid, domainError.Code);
        }

        [Fact]
        public void Purpose_must_be_valid_for_creation()
        {
            // Arrange
            var purpose = (OtpPurpose)999;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(purpose: purpose));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.Otp.PurposeIsInvalid, domainError.Code);
        }

        [Fact]
        public void All_validation_errors_should_be_returned()
        {

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOtp(email: "", hashedCode: " ", userId: Guid.Empty));

            Assert.Equal(3, exception.Errors.Count);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.Otp.EmailIsRequired);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.Otp.HashedCodeIsRequired);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.Otp.UserIdIsInvalid);

        }

        public static TheoryData<Guid?> ValidUserIds => [ Guid.NewGuid(), null ];

        public static TheoryData<DateTimeOffset> InvalidExpiresAt => [DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddMinutes(-5)];

        public static Otp CreateOtp(string email = "test@gmail.com", Guid? userId = null, string hashedCode = "valid-hashed-code", DateTimeOffset? expiresAt = null, OtpPurpose? purpose = null)
        {
            return new(email, userId, hashedCode, expiresAt ?? DateTimeOffset.UtcNow.AddMinutes(5), purpose ?? OtpPurpose.SignUp);
        }
    }
}
