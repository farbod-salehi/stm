using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using static STM.Domain.Exceptions.DomainErrors;

namespace STM.Domain.Entities.ClientEngagement
{
    public sealed class SessionMaterial
    {
        private const int TitleMaxLength = 200;

        private const int DescriptionMaxLength = 5000;

        private const int FileUrlMaxLength = 500;

        private SessionMaterial() { /* EF Core construction */ }

        public SessionMaterial(Guid sessionId, string title, string? description, string fileUrl, 
            SessionMaterialFileType fileType, Guid uploadedBy)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateSessionId(sessionId));
            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));
            errors.AddRange(ValidateFileType(fileType));
            errors.AddRange(ValidateFileUrl(fileUrl));
            errors.AddRange(ValidateUploadedBy(uploadedBy));

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Id = Guid.NewGuid();
            SessionId = sessionId;
            SetTitle(title);
            SetDescription(description);
            SetFileUrl(fileUrl);
            FileType = fileType;
            UploadedAt = DateTimeOffset.UtcNow;
            UploadedBy = uploadedBy;
            UpdatedAt = null;
            UpdatedBy = null;
        }

        public void UpdateDetails(string title, string? description, string fileUrl,
            SessionMaterialFileType fileType, Guid updatedBy)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));
            errors.AddRange(ValidateFileType(fileType));
            errors.AddRange(ValidateFileUrl(fileUrl));
            errors.AddRange(ValidateUpdatedBy(updatedBy));

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            SetTitle(title);
            SetDescription(description);
            SetFileUrl(fileUrl);
            FileType = fileType;
            UpdatedAt = DateTimeOffset.UtcNow;
            UpdatedBy = updatedBy;
        }

        private void SetTitle(string title)
        {
            Title = title.Trim();
        }

        private void SetDescription(string? description)
        {
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        }

        private void SetFileUrl(string fileUrl)
        {
            FileUrl = fileUrl.Trim();
        }

        private static List<DomainError> ValidateSessionId(Guid sessionId)
        {
            List<DomainError> errors = [];

            if (sessionId == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.SessionMaterial.SessionIdIsRequired));

            return errors;
        }

        private static List<DomainError> ValidateTitle(string title)
        {
            List<DomainError> errors = [];

            if(string.IsNullOrWhiteSpace(title))
                errors.Add(new DomainError(DomainErrors.SessionMaterial.TitleIsRequired));
            else if(title.Trim().Length > TitleMaxLength)
                errors.Add(new DomainError(DomainErrors.SessionMaterial.TitleIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateDescription(string? description)
        {
            List<DomainError> errors = [];

            if(!string.IsNullOrWhiteSpace(description) && description.Trim().Length > DescriptionMaxLength)
                errors.Add(new DomainError(DomainErrors.SessionMaterial.DescriptionIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateFileUrl(string fileUrl)
        {
            List<DomainError> errors = [];

            if (string.IsNullOrWhiteSpace(fileUrl))
                errors.Add(new DomainError(DomainErrors.SessionMaterial.FileUrlIsRequired));
            else if (fileUrl.Trim().Length > FileUrlMaxLength)
                errors.Add(new DomainError(DomainErrors.SessionMaterial.FileUrlIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateFileType(SessionMaterialFileType fileType)
        {
            List<DomainError> errors = [];

            if(!Enum.IsDefined(fileType))
                errors.Add(new DomainError(DomainErrors.SessionMaterial.FileTypeIsInvalid));

            return errors;
        }

        private static List<DomainError> ValidateUploadedBy(Guid uploadedBy)
        {
            List<DomainError> errors = [];

            if(uploadedBy == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.SessionMaterial.UploadedByIsRequired));

            return errors;
        }

        private static List<DomainError> ValidateUpdatedBy(Guid updatedBy)
        {
            List<DomainError> errors = [];

            if (updatedBy == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.SessionMaterial.UpdatedByIsRequired));

            return errors;
        }

        public Guid Id { get; private set; }

        public Guid SessionId { get; private set; }

        public string Title { get; private set; } = default!;

        public string? Description { get; private set; }

        public string FileUrl { get; private set; } = default!;

        public SessionMaterialFileType FileType { get; private set; }

        public DateTimeOffset UploadedAt { get; private set; }

        public Guid UploadedBy { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public Guid? UpdatedBy { get; private set; }

        public byte[] RowVersion { get; private set; } = default!;

        /* Navigation properties */

        public Session Session { get; private set; } = default!;

        public Users.User UploadedByUser { get; private set; } = default!;

        public Users.User? UpdatedByUser { get; private set; }
    }
}
