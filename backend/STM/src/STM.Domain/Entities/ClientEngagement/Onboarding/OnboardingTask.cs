using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Entities.ClientEngagement.Onboarding
{
    public sealed class OnboardingTask
    {
        private const int TitleMaxLength = 200;

        private const int DescriptionMaxLength = 5000;

        private OnboardingTask() { /* EF Core constructor */ }
        
        public OnboardingTask(Guid proposalId, string title, string? description, int order, DateTimeOffset? dueDate)
        {
            List<DomainError> errors = [];

            errors.AddRange(ValidateProposalId(proposalId));
            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));
            errors.AddRange(ValidateOrder(order));
                        
            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Id = Guid.NewGuid();
            ProposalId = proposalId;
            SetTitle(title);
            SetDescription(description);
            Status = OnboardingTaskStatus.Pending;
            Order = order;
            DueDate = dueDate;
            CompletedAt = null;
            CreatedAt = DateTimeOffset.UtcNow;
            UpdatedAt = null;
            IsDeleted = false;
            DeletedAt = null;
            DeletedBy = null;
        }

        public void UpdateDetails(string title, string? description, DateTimeOffset? dueDate)
        {
            if(IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.CannotUpdateDeletedTask)]);

            List<DomainError> errors = [];

            errors.AddRange(ValidateTitle(title));
            errors.AddRange(ValidateDescription(description));
            
            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            SetTitle(title);
            SetDescription(description);
            DueDate = dueDate;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateOrder(int order)
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.CannotUpdateDeletedTask)]);

            List<DomainError> errors = ValidateOrder(order);

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Order = order;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void MarkAsCompleted(DateTimeOffset completedAt)
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.CannotMarkCompletedDeletedTask)]);

            if(Status != OnboardingTaskStatus.Pending)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.OnlyPendingTaskCanBeCompleted)]);

            List<DomainError> errors = ValidateCompletedAt(completedAt);

            if (errors.Count > 0)
                throw new BusinessRuleException(errors);

            Status = OnboardingTaskStatus.Completed;
            CompletedAt = completedAt;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void MarkAsSkipped()
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.CannotMarkSkippedDeletedTask)]);

            if (Status != OnboardingTaskStatus.Pending)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.OnlyPendingTaskCanBeSkipped)]);

            Status = OnboardingTaskStatus.Skipped;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Delete(Guid deletedBy)
        {
            if (IsDeleted)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.IsAlreadyDeleted)]);

            if(deletedBy == Guid.Empty)
                throw new BusinessRuleException([new DomainError(DomainErrors.OnboardingTask.DeletedByIsRequired)]);

            IsDeleted = true;
            DeletedAt = DateTimeOffset.UtcNow;
            DeletedBy = deletedBy;
        }

        private void SetTitle(string title)
        {
            Title = title.Trim();
        }

        private void SetDescription(string? description)
        {
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        }

        private static List<DomainError> ValidateProposalId(Guid proposalId)
        {
            List<DomainError> errors = [];
            
            if(proposalId == Guid.Empty)
                errors.Add(new DomainError(DomainErrors.OnboardingTask.ProposalIdIsRequired));

            return errors;
        }

        private static List<DomainError> ValidateTitle(string title)
        {
            List<DomainError> errors = [];

            if (string.IsNullOrWhiteSpace(title))
                errors.Add(new DomainError(DomainErrors.OnboardingTask.TitleIsRequired));
            else if (title.Trim().Length > TitleMaxLength)
                errors.Add(new DomainError(DomainErrors.OnboardingTask.TitleIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateDescription(string? description)
        {
            List<DomainError> errors = [];

            if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > DescriptionMaxLength)
                errors.Add(new DomainError(DomainErrors.OnboardingTask.DescriptionIsTooLong));

            return errors;
        }

        private static List<DomainError> ValidateOrder(int order)
        {
            List<DomainError> errors = [];

            if (order < 0)
                errors.Add(new DomainError(DomainErrors.OnboardingTask.OrderIsInvalid));

            return errors;
        }

        
        private static List<DomainError> ValidateCompletedAt(DateTimeOffset completedAt)
        {
            List<DomainError> errors = [];

            if (completedAt > DateTimeOffset.UtcNow)
                errors.Add(new DomainError(DomainErrors.OnboardingTask.CompletedAtIsInvalid));

            return errors;
        }

        public Guid Id { get; private set; }

        public Guid ProposalId { get; private set; }

        public string Title { get; private set; } = default!;

        public string? Description { get; private set; }

        public OnboardingTaskStatus Status { get; private set; }

        public int Order { get; private set; }

        public DateTimeOffset? DueDate { get; private set; }

        public DateTimeOffset? CompletedAt { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public bool IsDeleted { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid? DeletedBy { get; private set; }

        public byte[] RowVersion { get; private set; } = default!;


        /* Navigation properties */

        public Proposal Proposal { get; private set; } = default!;

        public Users.User? DeletedByUser { get; private set; }
    }
}
