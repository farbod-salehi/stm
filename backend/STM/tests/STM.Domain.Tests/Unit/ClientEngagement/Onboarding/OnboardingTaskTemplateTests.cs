using STM.Domain.Entities.ClientEngagement.Onboarding;
using STM.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Tests.Unit.ClientEngagement.Onboarding
{
    public class OnboardingTaskTemplateTests
    {
        #region Creation

        [MemberData(nameof(ValidPackageIdAndDescription))]
        [Theory]
        public void Onboarding_task_template_must_be_created_and_returned_with_valid_inputs(Guid? packageId, string? description)
        {
            // Arrange
            var consultantId = Guid.NewGuid();
            var title = "OnboardingTaskTemplate title";
            var order = 1;

            var beforeCreateTime = DateTimeOffset.UtcNow;

            // Act
            OnboardingTaskTemplate onboardingTaskTemplate = new(consultantId, packageId, title, description, order);

            var afterCreateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.NotEqual(Guid.Empty, onboardingTaskTemplate.Id);
            Assert.Equal(consultantId, onboardingTaskTemplate.ConsultantId);
            Assert.Equal(packageId, onboardingTaskTemplate.PackageId);
            Assert.Equal(title, onboardingTaskTemplate.Title);
            Assert.Equal(description, onboardingTaskTemplate.Description);
            Assert.Equal(order, onboardingTaskTemplate.Order);
            Assert.InRange(onboardingTaskTemplate.CreatedAt, beforeCreateTime, afterCreateTime);
            Assert.Null(onboardingTaskTemplate.UpdatedAt);
            Assert.False(onboardingTaskTemplate.IsDeleted);
            Assert.Null(onboardingTaskTemplate.DeletedBy);
            Assert.Null(onboardingTaskTemplate.DeletedAt);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_creation(string? description)
        {
            //Act
            OnboardingTaskTemplate onboardingTaskTemplate = CreateOnboardingTaskTemplate(description: description);

            //Assert
            Assert.Null(onboardingTaskTemplate.Description);
        }

        #endregion

        #region Update

        [InlineData("OnboardingTaskTemplate new description")]
        [InlineData(null)]
        [Theory]
        public void Onboarding_task_template_details_must_be_updated_with_valid_inputs(string? newDescription)
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();
            
            var id = onboardingTaskTemplate.Id;
            var consultantId = onboardingTaskTemplate.ConsultantId;
            var packageId = onboardingTaskTemplate.PackageId;

            var newTitle = "OnboardingTaskTemplate new title";
           
            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTaskTemplate.UpdateDetails(newTitle, newDescription);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(id, onboardingTaskTemplate.Id);
            Assert.Equal(consultantId, onboardingTaskTemplate.ConsultantId);
            Assert.Equal(packageId, onboardingTaskTemplate.PackageId);
            Assert.Equal(newTitle, onboardingTaskTemplate.Title);
            Assert.Equal(newDescription, onboardingTaskTemplate.Description);
            Assert.NotNull(onboardingTaskTemplate.UpdatedAt);
            Assert.InRange(onboardingTaskTemplate.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }


        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_update(string? newDescription)
        {
            //Arrange
            OnboardingTaskTemplate onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            // Act
            onboardingTaskTemplate.UpdateDetails(onboardingTaskTemplate.Title, newDescription);

            //Assert
            Assert.Null(onboardingTaskTemplate.Description);
        }

        [InlineData(0)]
        [InlineData(1)]
        [InlineData(100)]
        [Theory]
        public void Order_must_be_updated_with_valid_values(int newOrder)
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var id = onboardingTaskTemplate.Id;
            var consultantId = onboardingTaskTemplate.ConsultantId;
            var packageId = onboardingTaskTemplate.PackageId;

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTaskTemplate.UpdateOrder(newOrder);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(id, onboardingTaskTemplate.Id);
            Assert.Equal(consultantId, onboardingTaskTemplate.ConsultantId);
            Assert.Equal(packageId, onboardingTaskTemplate.PackageId);
            Assert.Equal(newOrder, onboardingTaskTemplate.Order);
            Assert.NotNull(onboardingTaskTemplate.UpdatedAt);
            Assert.InRange(onboardingTaskTemplate.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }

        #endregion

        #region Delete

        [Fact]
        public void Onboarding_task_template_must_be_deleted_with_valid_inputs()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var deletedBy = Guid.NewGuid();

            var beforeDeleteTime = DateTimeOffset.UtcNow;

            // Act
            onboardingTaskTemplate.Delete(deletedBy);

            var afterDeleteTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.True(onboardingTaskTemplate.IsDeleted);
            Assert.Equal(deletedBy, onboardingTaskTemplate.DeletedBy);
            Assert.NotNull(onboardingTaskTemplate.DeletedAt);
            Assert.InRange(onboardingTaskTemplate.DeletedAt ?? default, beforeDeleteTime, afterDeleteTime);
        }

        #endregion

        #region Trim Values

        [Fact]
        public void Title_and_description_must_be_trimmed_on_creation()
        {
            // Arrange
            var title = "  OnboardingTaskTemplate title  ";
            var description = "  OnboardingTaskTemplate description  ";

            // Act
            OnboardingTaskTemplate onboardingTaskTemplate = CreateOnboardingTaskTemplate(title: title, description: description);

            // Assert
            Assert.Equal("OnboardingTaskTemplate title", onboardingTaskTemplate.Title);
            Assert.Equal("OnboardingTaskTemplate description", onboardingTaskTemplate.Description);
        }

        [Fact]
        public void Title_and_description_must_be_trimmed_on_update()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var newTitle = "  OnboardingTaskTemplate new title  ";
            var newDescription = "  OnboardingTaskTemplate new description  ";

            // Act
            onboardingTaskTemplate.UpdateDetails(newTitle, newDescription);

            // Assert
            Assert.Equal("OnboardingTaskTemplate new title", onboardingTaskTemplate.Title);
            Assert.Equal("OnboardingTaskTemplate new description", onboardingTaskTemplate.Description);
        }

        #endregion

        #region Validations

        [Fact]
        public void ConsultantId_is_required_for_creation()
        {
            // Arrange
            var consultantId = Guid.Empty;
            
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTaskTemplate(consultantId: consultantId));
            
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.ConsultantIdIsRequired, domainError.Code);
        }

        [Fact]
        public void Package_id_must_be_valid_for_creation()
        {
            // Arrange
            var packageId = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTaskTemplate(packageId: packageId));
            
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.PackageIdIsInvalid, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_creation(string? title)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTaskTemplate(title: title!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.TitleIsRequired, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_update(string? newTitle)
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var title = onboardingTaskTemplate.Title;
            var updatedAt = onboardingTaskTemplate.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.UpdateDetails(newTitle!, onboardingTaskTemplate.Description));
            
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.TitleIsRequired, domainError.Code);
            Assert.Equal(title, onboardingTaskTemplate.Title);
            Assert.Null(updatedAt);
        }

        [Fact]
        public void Title_should_not_exceed_200_for_creation()
        {
            // Arrange
            var title = new string('A', 201); 

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTaskTemplate(title: title));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.TitleIsTooLong, domainError.Code);
        }

        [Fact]
        public void Title_should_not_exceed_200_for_update()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var newTitle = new string('A', 201);

            var title = onboardingTaskTemplate.Title;
            var updatedAt = onboardingTaskTemplate.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.UpdateDetails(newTitle, onboardingTaskTemplate.Description));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.TitleIsTooLong, domainError.Code);
            Assert.Equal(title, onboardingTaskTemplate.Title);
            Assert.Null(updatedAt);
        }

        [Fact]
        public void Description_should_not_exceed_5000_for_creation()
        {
            // Arrange
            var description = new string('A', 5001);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTaskTemplate(description: description));
            
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.DescriptionIsTooLong, domainError.Code);
        }

        [Fact]
        public void Description_should_not_exceed_5000_for_update()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var newDescription = new string('A', 5001);

            var description = onboardingTaskTemplate.Description;
            var updatedAt = onboardingTaskTemplate.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.UpdateDetails(onboardingTaskTemplate.Title, newDescription));
            
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.DescriptionIsTooLong, domainError.Code);
            Assert.Equal(description, onboardingTaskTemplate.Description);
            Assert.Null(updatedAt);
        }

        [InlineData(-1)]
        [InlineData(-10)]
        [Theory]
        public void Order_must_be_non_negative_for_creation(int order)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateOnboardingTaskTemplate(order: order));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.OrderIsInvalid, domainError.Code);
        }

        [InlineData(-1)]
        [InlineData(-10)]
        [Theory]
        public void Order_must_be_non_negative_for_update(int newOrder)
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var order = onboardingTaskTemplate.Order;
            var updatedAt = onboardingTaskTemplate.UpdatedAt;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.UpdateOrder(newOrder));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.OrderIsInvalid, domainError.Code);
            Assert.Equal(order, onboardingTaskTemplate.Order);
            Assert.Null(updatedAt);
        }

        [Fact]
        public void Deleted_onboarding_task_template_cannot_be_updated()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var title = onboardingTaskTemplate.Title;
            var description = onboardingTaskTemplate.Description;

            onboardingTaskTemplate.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.UpdateDetails("New Title", "New Description"));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.CannotUpdateDeletedTemplate, domainError.Code);
            Assert.Equal(title, onboardingTaskTemplate.Title);
            Assert.Equal(description, onboardingTaskTemplate.Description);
        }

        [Fact]
        public void Order_cannot_be_updated_for_deleted_onboarding_task_template()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var order = onboardingTaskTemplate.Order;

            onboardingTaskTemplate.Delete(Guid.NewGuid());

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.UpdateOrder(2));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.CannotUpdateDeletedTemplate, domainError.Code);
            Assert.Equal(order, onboardingTaskTemplate.Order);
        }


        [Fact]
        public void Deleted_onboarding_task_template_cannot_be_deleted_again()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var deletedBy = Guid.NewGuid();

            onboardingTaskTemplate.Delete(deletedBy);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.Delete(Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.IsAlreadyDeleted, domainError.Code);
            Assert.Equal(deletedBy, onboardingTaskTemplate.DeletedBy);
        }

        [Fact]
        public void Deleted_by_is_required_for_deletion()
        {
            // Arrange
            var onboardingTaskTemplate = CreateOnboardingTaskTemplate();

            var deletedBy = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => onboardingTaskTemplate.Delete(deletedBy));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.OnboardingTaskTemplate.DeletedByIsRequired, domainError.Code);
            Assert.False(onboardingTaskTemplate.IsDeleted);

        }

        #endregion

        [Fact]
        public void Multiple_validation_errors_must_be_returned_for_creation()
        {
            // Arrange
            var consultantId = Guid.Empty;
            var packageId = Guid.Empty;
            var title = "";
            var description = new string('A', 5001);
            var order = -1;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => new OnboardingTaskTemplate(consultantId, packageId, title, description, order));

            Assert.Equal(5, exception.Errors.Count);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.OnboardingTaskTemplate.ConsultantIdIsRequired);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.OnboardingTaskTemplate.PackageIdIsInvalid);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.OnboardingTaskTemplate.TitleIsRequired);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.OnboardingTaskTemplate.DescriptionIsTooLong);
            Assert.Contains(exception.Errors, e => e.Code == DomainErrors.OnboardingTaskTemplate.OrderIsInvalid);

        }

        public static TheoryData<Guid?, string?> ValidPackageIdAndDescription() => new()
        {
            { Guid.NewGuid(), "OnboardingTaskTemplate description" },
            { null, null },
            { Guid.NewGuid(), null },
            { null, "OnboardingTaskTemplate description" }
        };

        public static OnboardingTaskTemplate CreateOnboardingTaskTemplate(Guid? consultantId = null, Guid? packageId = null, 
            string title = "OnboardingTaskTemplate title", string? description = "OnboardingTaskTemplate description", int order = 1)

        {
            return new(consultantId ?? Guid.NewGuid(), packageId ?? Guid.NewGuid(), title, description, order);
        }
    }
}
