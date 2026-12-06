using STM.Domain.Exceptions;

namespace STM.Domain.Entities.Users
{
    public sealed class UserSession
    {
        private const int DeviceIdMaxLength = 64;

        private const int DeviceNameMaxLength = 128;

        private UserSession() { /* EF Core constructor */ }

        public UserSession(Guid userId, string deviceId, string? deviceName)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateUserId(userId));
            errors.AddRange(ValidateDeviceId(deviceId));
            errors.AddRange(ValidateDeviceName(deviceName));

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Id = Guid.NewGuid();
            UserId = userId;
            SetDeviceId(deviceId);
            SetDeviceName(deviceName);
            IsActive = true;

            var now = DateTimeOffset.UtcNow;
            CreatedAt =  now;
            LastActivityAt = now;            
        }
        
        private void SetDeviceId(string deviceId)
        {
            DeviceId = deviceId.Trim();
        }

        private void SetDeviceName(string? deviceName)
        {
            DeviceName = string.IsNullOrWhiteSpace(deviceName) ? null : deviceName.Trim();
        }

        public void Deactivate()
        {
            if(IsActive == false)
                throw new BusinessRuleException([new DomainError(DomainErrors.UserSession.IsAlreadyInactive)]);

            IsActive = false;
        }

        public void SetLastActivityAt(DateTimeOffset lastActivityAt)
        {
            if (IsActive == false)
                throw new BusinessRuleException([new DomainError(DomainErrors.UserSession.InactiveSessionDoesNotHaveActivity)]);

            if (lastActivityAt < CreatedAt || lastActivityAt < LastActivityAt)
                throw new BusinessRuleException([new DomainError(DomainErrors.UserSession.LastActivityAtIsInvalid)]);
            
            LastActivityAt = lastActivityAt;
        }

        private static List<DomainError> ValidateUserId(Guid userId)
        {
            List<DomainError> errors = [];

            if (userId == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.UserSession.UserIdIsRequired));

            return errors;
        }

        private static List<DomainError> ValidateDeviceId(string deviceId)
        {
            List<DomainError> errors = [];

            if(string.IsNullOrWhiteSpace(deviceId))
                errors.Add(new DomainError(DomainErrors.UserSession.DeviceIdIsRequired));
            else if(deviceId.Trim().Length > DeviceIdMaxLength)
                errors.Add(new DomainError(DomainErrors.UserSession.DeviceIdIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateDeviceName(string? deviceName)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(deviceName) && deviceName.Trim().Length > DeviceNameMaxLength)
                errors.Add(new DomainError(DomainErrors.UserSession.DeviceNameIsTooLong));

            return errors;
        }

        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        public string DeviceId { get; private set; } = default!;

        public string? DeviceName { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public bool IsActive { get; private set; }

        public DateTimeOffset LastActivityAt { get; private set; }

        public byte[] RowVersion { get; private set; } = default!;


        /* Navigation properties */

        public Users.User User { get; private set; } = default!;
    }
}
