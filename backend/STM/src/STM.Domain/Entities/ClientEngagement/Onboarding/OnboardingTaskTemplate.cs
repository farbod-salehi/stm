using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Entities.ClientEngagement.Onboarding
{
    public sealed class OnboardingTaskTemplate
    {
        private const int TitleMaxLength = 200;

        private const int DescriptionMaxLength = 5000;

        private OnboardingTaskTemplate() { /* EF Core construction */ }
        
        public OnboardingTaskTemplate(Guid consultantId, Guid? packageId, string title, string? description, int order)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateConsultantId(consultantId));
            errors.AddRange(ValidatePackageId(packageId));
            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));
            errors.AddRange(ValidateOrder(order));

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Id = Guid.NewGuid();
            ConsultantId = consultantId;
            PackageId = packageId;
            SetTitle(title);
            SetDescription(description);
            Order = order;
            CreatedAt = DateTimeOffset.UtcNow;
            UpdatedAt = null;
            IsDeleted = false;
            DeletedBy = null;
            DeletedAt = null;
        }

        public void UpdateDetails(string title, string? description)
        {
            if(IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTaskTemplate.CannotUpdateDeletedTemplate)]);

            List<DomainError> errors = [];

            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            SetTitle(title);
            SetDescription(description);
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateOrder(int order)
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTaskTemplate.CannotUpdateDeletedTemplate)]);

            List<DomainError> errors = ValidateOrder(order);

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Order = order;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Delete(Guid deletedBy)
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTaskTemplate.IsAlreadyDeleted)]);

            if (deletedBy == Guid.Empty)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTaskTemplate.DeletedByIsRequired)]);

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

        private static List<DomainError> ValidateConsultantId(Guid consultantId)
        {
            List<DomainError> errors = [];

            if (consultantId == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.OnboardingTaskTemplate.ConsultantIdIsRequired));

            return errors;
        }

        private static List<DomainError> ValidatePackageId(Guid? packageId)
        {
            List<DomainError> errors = [];

            if (packageId.HasValue && packageId.Value == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.OnboardingTaskTemplate.PackageIdIsInvalid));

            return errors;
        }

        private static List<DomainError> ValidateTitle(string title)
        {
            List<DomainError> errors = [];

            if (string.IsNullOrWhiteSpace(title))
                errors.Add(new DomainError(DomainErrors.OnboardingTaskTemplate.TitleIsRequired));
            else if (title.Trim().Length > TitleMaxLength)
                errors.Add(new DomainError(DomainErrors.OnboardingTaskTemplate.TitleIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateDescription(string? description)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > DescriptionMaxLength)
                errors.Add(new DomainError(DomainErrors.OnboardingTaskTemplate.DescriptionIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateOrder(int order)
        {
            List<DomainError> errors = [];

            if (order < 0)
                errors.Add(new DomainError(DomainErrors.OnboardingTaskTemplate.OrderIsInvalid));

            return errors;
        }

        public Guid Id { get; private set; }

        public Guid ConsultantId { get; private set; }

        public Guid? PackageId { get; private set; }

        public string Title { get; private set; } = default!;

        public string? Description { get; private set; }

        public int Order { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public bool IsDeleted { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid? DeletedBy { get; private set; }

        public byte[] RowVersion { get; private set; } = default!;

        
        /* Navigation properties */

        public Users.User Consultant { get; private set; } = default!;

        public Package? Package { get; private set; }

        public Users.User? DeletedByUser { get; private set; }

    }
}
