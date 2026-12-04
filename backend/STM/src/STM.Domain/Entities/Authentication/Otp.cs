using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Mail;
using System.Text;

namespace STM.Domain.Entities.Authentication
{
    public sealed class Otp
    {
        private const int EmailMaxLength = 256;
        private const int HashedCodeMaxLength = 256;

        private Otp() { /* EF Core constructor */ }

        public Otp(string email, Guid? userId, string hashedCode, DateTimeOffset expiresAt, OtpPurpose purpose)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateEmail(email));
            errors.AddRange(ValidateUserId(userId));
            errors.AddRange(ValidateHashedCode(hashedCode));
            errors.AddRange(ValidateExpiresAt(expiresAt));
            errors.AddRange(ValidatePurpose(purpose));

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Id = Guid.NewGuid();
            SetEmail(email);
            UserId = userId;
            SetHashedCode(hashedCode);
            ExpiresAt = expiresAt;
            Attempts = 0;
            Purpose = purpose;         
        }

        public void MarkAttempt()
        {
            Attempts++;
        }

        public bool IsExpired()
        {
            return ExpiresAt <= DateTimeOffset.UtcNow;
        }

        private void SetEmail(string email)
        {
            Email = email.Trim();
        }

        private void SetHashedCode(string hashedCode)
        {
            HashedCode = hashedCode.Trim();
        }

        private static List<DomainError> ValidateEmail(string email)
        {
            List<DomainError> errors = [];

            if (string.IsNullOrWhiteSpace(email))
                errors.Add(new DomainError(DomainErrors.Otp.EmailIsRequired));
            else if(email.Trim().Length > EmailMaxLength)
                errors.Add(new DomainError(DomainErrors.Otp.EmailIsTooLong));

            if (errors.Count > 0)
                return errors;

            try
            {
                _ = new MailAddress(email.Trim());
            }
            catch
            {
                errors.Add(new DomainError(DomainErrors.Otp.EmailIsInvalid));
            }


            return errors;
        }

        private static List<DomainError> ValidateUserId(Guid? userId)
        {
            List<DomainError> errors = [];

            if(userId.HasValue && userId.Value == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.Otp.UserIdIsInvalid));

            return errors;
        }

        private static List<DomainError> ValidateHashedCode(string hashedCode)
        {
            List<DomainError> errors = [];

            if(string.IsNullOrWhiteSpace(hashedCode))
                errors.Add(new DomainError(DomainErrors.Otp.HashedCodeIsRequired));
            else if(hashedCode.Trim().Length > HashedCodeMaxLength)
                errors.Add(new DomainError(DomainErrors.Otp.HashedCodeIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateExpiresAt(DateTimeOffset expiresAt)
        {
            List<DomainError> errors = [];

            if(expiresAt <= DateTimeOffset.UtcNow)
                errors.Add(new DomainError(DomainErrors.Otp.ExpiresAtIsInvalid));

            return errors;
        }

        private static List<DomainError> ValidatePurpose(OtpPurpose purpose)
        {
            List<DomainError> errors = [];

            if(!Enum.IsDefined(purpose))
                errors.Add(new DomainError(DomainErrors.Otp.PurposeIsInvalid));

            return errors;
        }

        public Guid Id { get; private set; }

        public string Email { get; private set; } = default!;

        public Guid? UserId { get; private set; }

        public string HashedCode { get; private set; } = default!;

        public DateTimeOffset ExpiresAt { get; private set; }

        public int Attempts { get; private set; }

        public OtpPurpose Purpose { get; private set; }

        public byte[] RowVersion { get; private set; } = default!;

        /* Navigation properties */

        public Users.User? User { get; private set; }
    }
}
