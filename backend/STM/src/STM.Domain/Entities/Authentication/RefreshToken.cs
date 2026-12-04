using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace STM.Domain.Entities.Authentication
{
    public sealed class RefreshToken
    {
        private const int TokenHashMaxLength = 256;

        private const int DeviceIdMaxLength = 64;

        private const int IpAddressMaxLength = 64;

        private const int UserAgentMaxLength = 256;

        private RefreshToken() { /* EF Core constructor */ }

        public RefreshToken(Guid userId, string tokenHash, DateTimeOffset expiresAt, string deviceId, string? ipAddress, string? userAgent)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateUserId(userId));
            errors.AddRange(ValidateTokenHash(tokenHash));
            errors.AddRange(ValidateExpiresAt(expiresAt));
            errors.AddRange(ValidateDeviceId(deviceId));
            errors.AddRange(ValidateIpAddress(ipAddress));
            errors.AddRange(ValidateUserAgent(userAgent));

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Id = Guid.NewGuid();
            UserId = userId;
            SetTokenHash(tokenHash);
            ExpiresAt = expiresAt;
            SetDeviceId(deviceId);
            SetIpAddress(ipAddress);
            SetUserAgent(userAgent);
            CreatedAt = DateTimeOffset.UtcNow;
        }

        private void SetTokenHash(string tokenHash)
        {
            TokenHash = tokenHash.Trim();
        }

        private void SetDeviceId(string deviceId)
        {
            DeviceId = deviceId.Trim();
        }

        private void SetIpAddress(string? ipAddress)
        {
            IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();
        }

        private void SetUserAgent(string? userAgent)
        {
            UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent.Trim();
        }

        private static List<DomainError> ValidateUserId(Guid userId)
        {
            List<DomainError> errors = [];

            if (userId == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.RefreshToken.UserIdIsRequired));

            return errors;
        }

        private static List<DomainError> ValidateTokenHash(string tokenHash)
        {
            List<DomainError> errors = [];

            if(string.IsNullOrWhiteSpace(tokenHash))
                errors.Add(new DomainError(DomainErrors.RefreshToken.TokenHashIsRequired));
            else if (tokenHash.Trim().Length > TokenHashMaxLength)
                errors.Add(new DomainError(DomainErrors.RefreshToken.TokenHashIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateExpiresAt(DateTimeOffset expiresAt)
        {
            List<DomainError> errors = [];

            if(expiresAt <= DateTimeOffset.UtcNow)
                errors.Add(new DomainError(DomainErrors.RefreshToken.ExpiresAtIsInvalid));

            return errors;
        }

        private static List<DomainError> ValidateDeviceId(string deviceId)
        {
            List<DomainError> errors = [];

            if (string.IsNullOrWhiteSpace(deviceId))
                errors.Add(new DomainError(DomainErrors.RefreshToken.DeviceIdIsRequired));
            else if (deviceId.Trim().Length > DeviceIdMaxLength)
                errors.Add(new DomainError(DomainErrors.RefreshToken.DeviceIdIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateIpAddress(string? ipAddress)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(ipAddress))
            {
                string trimmedIpAddress = ipAddress.Trim();

                if (trimmedIpAddress.Length > IpAddressMaxLength)
                    errors.Add(new DomainError(DomainErrors.RefreshToken.IpAddressIsTooLong));
                else if (!IPAddress.TryParse(trimmedIpAddress, out _))
                    errors.Add(new DomainError(DomainErrors.RefreshToken.IpAddressIsInvalid));
            }

            return errors;
        }

        private static List<DomainError> ValidateUserAgent(string? userAgent)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(userAgent) && userAgent.Trim().Length > UserAgentMaxLength)
                errors.Add(new DomainError(DomainErrors.RefreshToken.UserAgentIsTooLong));

            return errors;
        }


        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        public string TokenHash { get; private set; } = default!;

        public DateTimeOffset ExpiresAt { get; private set; }

        public string DeviceId { get; private set; } = default!;

        public string? IpAddress { get; private set; }

        public string? UserAgent { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public byte[] RowVersion { get; private set; } = default!;

        /* Navigation properties */

        public Users.User User { get; private set; } = default!;


    }
}
