using STM.Domain.Entities.ClientEngagement.Onboarding;
using STM.Domain.Exceptions;

namespace STM.Domain.Tests.Unit.ClientEngagement.Onboarding
{
    public class OnboardingTaskTests
    {
        #region Creation

        [MemberData(nameof(ValidDescriptionAndDueDateForCreation))]
        [Theory]
        public void Onboarding_task_must_be_created_and_returned_with_valid_inputs(string? description, DateTimeOffset? dueDate)
        {
            // Arrange
            var proposalId = Guid.NewGuid();
            var title = "Onboarding task title";
            var order = 0;

            var beforeCreationTime = DateTimeOffset.UtcNow;

            // Act
            OnboardingTask onboardingTask = new(proposalId, title, description, order, dueDate);

            var afterCreationTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.NotEqual(Guid.Empty, onboardingTask.Id);
            Assert.Equal(proposalId, onboardingTask.ProposalId);
            Assert.Equal(title, onboardingTask.Title);
            Assert.Equal(description, onboardingTask.Description);
            Assert.Equal(order, onboardingTask.Order);
            Assert.Equal(dueDate, onboardingTask.DueDate);
            Assert.Equal(OnboardingTaskStatus.Pending, onboardingTask.Status);
            Assert.InRange(onboardingTask.CreatedAt, beforeCreationTime, afterCreationTime);
            Assert.Null(onboardingTask.CompletedAt);
            Assert.Null(onboardingTask.UpdatedAt);
            Assert.False(onboardingTask.IsDeleted);
            Assert.Null(onboardingTask.DeletedAt);
            Assert.Null(onboardingTask.DeletedBy);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_creation(string? description)
        {
            // Act
            OnboardingTask onboardingTask = CreateOnboardingTask(description: description);

            // Assert
            Assert.Null(onboardingTask.Description);
        }

        #endregion

        #region Update

        [MemberData(nameof(ValidDescriptionAndDueDateForUpdate))]
        [Theory]
        public void Onboarding_task_must_be_updated_with_valid_inputs(string? newDescription, DateTimeOffset? newDueDate)
        {
            // Arrange
            var onboardingTask = CreateOnboardingTask();

            var newTitle = "Onboarding task new title";
            
            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTask.UpdateDetails(newTitle, newDescription, newDueDate);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(newTitle, onboardingTask.Title);
            Assert.Equal(newDescription, onboardingTask.Description);
            Assert.Equal(newDueDate, onboardingTask.DueDate);
            Assert.NotNull(onboardingTask.UpdatedAt);
            Assert.InRange(onboardingTask.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_update(string? newDescription)
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            // Act
            onboardingTask.UpdateDetails(onboardingTask.Title, newDescription, onboardingTask.DueDate);

            // Assert
            Assert.Null(onboardingTask.Description);
        }

        [InlineData(0)]
        [InlineData(1)]
        [InlineData(100)]
        [Theory]
        public void Order_must_be_updated_with_valid_values(int newOrder)
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTask.UpdateOrder(newOrder);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(newOrder, onboardingTask.Order);
            Assert.NotNull(onboardingTask.UpdatedAt);
            Assert.InRange(onboardingTask.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }

        [Fact]
        public void Onboarding_task_can_be_completed_when_it_is_pending()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var completedAt = DateTimeOffset.UtcNow;

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTask.MarkAsCompleted(completedAt);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(OnboardingTaskStatus.Completed, onboardingTask.Status);
            Assert.Equal(completedAt, onboardingTask.CompletedAt);
            Assert.NotNull(onboardingTask.UpdatedAt);
            Assert.InRange(onboardingTask.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }

        [Fact]
        public void Onboarding_task_can_be_skipped_when_it_is_pending()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTask.MarkAsSkipped();

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(OnboardingTaskStatus.Skipped, onboardingTask.Status);
            Assert.Null(onboardingTask.CompletedAt);
            Assert.NotNull(onboardingTask.UpdatedAt);
            Assert.InRange(onboardingTask.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }

        #endregion

        #region Delete

        [Fact]
        public void Onboarding_task_can_be_delete_when_input_is_valid()
        {
            // Arange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var deletedBy = Guid.NewGuid();

            var beforeDeleteTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTask.Delete(deletedBy);

            var afterDeleteTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.True(onboardingTask.IsDeleted);
            Assert.Equal(deletedBy, onboardingTask.DeletedBy);
            Assert.NotNull(onboardingTask.DeletedAt);
            Assert.InRange(onboardingTask.DeletedAt ?? default, beforeDeleteTime, afterDeleteTime);
        }

        #endregion

        #region Trim Values

        [Fact]
        public void Title_must_be_trimmed_for_creation()
        {
            // Arrange
            var title = " onboarding task title ";

            // Act
            OnboardingTask onboardingTask = CreateOnboardingTask(title: title);

            // Assert
            Assert.Equal("onboarding task title", onboardingTask.Title);
        }

        [Fact]
        public void Title_must_be_trimmed_for_update()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();
            
            var newTitle = " onboarding task new title ";

            // Act
            onboardingTask.UpdateDetails(newTitle, onboardingTask.Description, onboardingTask.DueDate);

            // Assert
            Assert.Equal("onboarding task new title", onboardingTask.Title);
        }

        [Fact]
        public void Description_must_be_trimmed_for_creation()
        {
            // Arrange
            var description = " onboarding task description ";

            // Act
            OnboardingTask onboardingTask = CreateOnboardingTask(description: description);

            // Assert
            Assert.Equal("onboarding task description", onboardingTask.Description);
        }

        [Fact]
        public void Description_must_be_trimmed_for_update()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var newDescription = " onboarding task new description ";

            // Act
            onboardingTask.UpdateDetails(onboardingTask.Title, newDescription, onboardingTask.DueDate);

            // Assert
            Assert.Equal("onboarding task new description", onboardingTask.Description);
        }

        #endregion

        #region Validations

        [Fact]
        public void Proposal_id_is_required_for_creation()
        {
            // Arrange
            var proposalId = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTask(proposalId: proposalId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.ProposalIdIsRequired, domainError.Code);

        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_creation(string? title)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTask(title: title!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.TitleIsRequired, domainError.Code);

        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_update(string? newTitle)
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var title = onboardingTask.Title;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.UpdateDetails(newTitle!, onboardingTask.Description, onboardingTask.DueDate));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.TitleIsRequired, domainError.Code);
            Assert.Equal(title, onboardingTask.Title);
            Assert.Null(onboardingTask.UpdatedAt);
        }

        [Fact]
        public void Title_length_should_not_exceed_200_characters_for_creation()
        {
            // Arrange
            var title = new string('A', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTask(title: title));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.TitleIsTooLong, domainError.Code);
        }

        [Fact]
        public void Title_length_should_not_exceed_200_characters_for_update()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var title = onboardingTask.Title;

            var newTitle = new string('A', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.UpdateDetails(newTitle, onboardingTask.Description, onboardingTask.DueDate));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.TitleIsTooLong, domainError.Code);
            Assert.Equal(title, onboardingTask.Title);
            Assert.Null(onboardingTask.UpdatedAt);
        }

        [Fact]
        public void Description_length_should_not_exceed_5000_characters_for_creation()
        {
            // Arrange
            var description = new string('A', 5001);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTask(description: description));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.DescriptionIsTooLong, domainError.Code);
        }

        [Fact]
        public void Description_length_should_not_exceed_5000_characters_for_update()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var description = onboardingTask.Description;

            var newDescription = new string('A', 5001);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.UpdateDetails(onboardingTask.Title, newDescription, onboardingTask.DueDate));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.DescriptionIsTooLong, domainError.Code);
            Assert.Equal(description, onboardingTask.Description);
            Assert.Null(onboardingTask.UpdatedAt);
        }

        [InlineData(-1)]
        [InlineData(-100)]
        [Theory]
        public void Order_cannnot_be_negative_for_creation(int order)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTask(order: order));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.OrderIsInvalid, domainError.Code);
        }

        [InlineData(-1)]
        [InlineData(-100)]
        [Theory]
        public void Order_cannnot_be_negative_for_update(int newOrder)
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var order = onboardingTask.Order;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.UpdateOrder(newOrder));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.OrderIsInvalid, domainError.Code);
            Assert.Equal(order, onboardingTask.Order);
            Assert.Null(onboardingTask.UpdatedAt);
        }

        [MemberData(nameof(FutureDateTimes))]
        [Theory]
        public void Completed_at_cannot_be_in_the_future(DateTimeOffset completedAt)
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.MarkAsCompleted(completedAt));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.CompletedAtIsInvalid, domainError.Code);
            Assert.NotEqual(OnboardingTaskStatus.Completed, onboardingTask.Status);
            Assert.Null(onboardingTask.CompletedAt);
            Assert.Null(onboardingTask.UpdatedAt);
        }

        [Fact]
        public void Update_details_when_task_is_deleted_must_throw_an_exception()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var title = onboardingTask.Title;

            onboardingTask.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.UpdateDetails("onboarding task new title", onboardingTask.Description, onboardingTask.DueDate));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.CannotUpdateDeletedTask, domainError.Code);
            Assert.Null(onboardingTask.UpdatedAt);
            Assert.Equal(title, onboardingTask.Title);
        }

        [Fact]
        public void Update_order_when_task_is_deleted_must_throw_an_exception()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var order = onboardingTask.Order;

            onboardingTask.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.UpdateOrder(5));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.CannotUpdateDeletedTask, domainError.Code);
            Assert.Null(onboardingTask.UpdatedAt);
            Assert.Equal(order, onboardingTask.Order);
        }

        [Fact]
        public void Deleted_task_cannot_be_marked_as_completed()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var status = onboardingTask.Status;

            onboardingTask.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.MarkAsCompleted(DateTimeOffset.UtcNow));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.CannotMarkCompletedDeletedTask, domainError.Code);
            Assert.Null(onboardingTask.UpdatedAt);
            Assert.Null(onboardingTask.CompletedAt);
            Assert.Equal(status, onboardingTask.Status);
        }


        [Fact]
        public void Only_pending_task_can_be_marked_as_completed()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            onboardingTask.MarkAsSkipped();

            var status = onboardingTask.Status;
            var updatedAt = onboardingTask.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.MarkAsCompleted(DateTimeOffset.UtcNow));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.OnlyPendingTaskCanBeCompleted, domainError.Code);
            Assert.Null(onboardingTask.CompletedAt);
            Assert.Equal(status, onboardingTask.Status);
            Assert.Equal(updatedAt, onboardingTask.UpdatedAt);
        }

        [Fact]
        public void Deleted_task_cannot_be_marked_as_skipped()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var status = onboardingTask.Status;

            onboardingTask.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.MarkAsSkipped());

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.CannotMarkSkippedDeletedTask, domainError.Code);
            Assert.Null(onboardingTask.UpdatedAt);
            Assert.Equal(status, onboardingTask.Status);
        }

        [Fact]
        public void Only_pending_task_can_be_marked_as_skipped()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            onboardingTask.MarkAsCompleted(DateTimeOffset.UtcNow);

            var status = onboardingTask.Status;
            var updatedAt = onboardingTask.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.MarkAsSkipped());

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.OnlyPendingTaskCanBeSkipped, domainError.Code);
            Assert.Equal(status, onboardingTask.Status);
            Assert.Equal(updatedAt, onboardingTask.UpdatedAt);
        }

        [Fact]
        public void Deleted_task_cannot_be_deleted_again()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var deletedBy = Guid.NewGuid();
            
            onboardingTask.Delete(deletedBy);

            var deletedAt = onboardingTask.DeletedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.Delete(Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.IsAlreadyDeleted, domainError.Code);
            Assert.Equal(deletedBy, onboardingTask.DeletedBy);
            Assert.Equal(deletedAt, onboardingTask.DeletedAt);
        }

        [Fact]
        public void Deleted_by_is_required_for_delete()
        {
            // Arrange
            OnboardingTask onboardingTask = CreateOnboardingTask();

            var deletedBy = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTask.Delete(deletedBy));
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTask.DeletedByIsRequired, domainError.Code);
            Assert.False(onboardingTask.IsDeleted);
        }

        #endregion

        public static TheoryData<string?, DateTimeOffset?> ValidDescriptionAndDueDateForCreation() => new()
        {
            { "Onboarding task description", DateTimeOffset.UtcNow.AddDays(-2) },
            { null, null },
            { null, DateTimeOffset.UtcNow.AddDays(2) },
            { "Onboarding task description", null}
        };

        public static TheoryData<string?, DateTimeOffset?> ValidDescriptionAndDueDateForUpdate() => new()
        {
            { "Onboarding task new description", DateTimeOffset.UtcNow.AddDays(-2) },
            { null, null },
            { null, DateTimeOffset.UtcNow.AddDays(2) },
            { "Onboarding task new description", null}
        };

        public static TheoryData<DateTimeOffset> FutureDateTimes => 
            [ 
                DateTimeOffset.UtcNow.AddMinutes(10), 
                DateTimeOffset.UtcNow.AddDays(1) 
            ];

        public static OnboardingTask CreateOnboardingTask(Guid? proposalId = null, string title = "Onboarding task title", string? description = "Onboarding task description", int order = 0, DateTimeOffset? dueDate = null)

        {
            return new(proposalId ?? Guid.NewGuid(), title, description, order, dueDate);
        }

    }
}
