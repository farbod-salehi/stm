using STM.Domain.Entities.ClientEngagement;
using STM.Domain.Exceptions;


namespace STM.Domain.Tests.Unit.ClientEngagement
{
    public class SessionMaterialTests
    {
        [InlineData("session material description")]
        [InlineData(null)]
        [Theory]
        public void Session_material_must_be_created_and_returned_with_valid_inputs(string? description)
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var title = "session material description";
            var fileUrl = "https://example.com/file.pdf";
            var fileType = SessionMaterialFileType.Pdf;
            var uploadedBy = Guid.NewGuid();

            var beforeUploadTime = DateTimeOffset.UtcNow;

            // Act
            SessionMaterial sessionMaterial = new(sessionId, title, description, fileUrl, fileType, uploadedBy);

            var afterUploadTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.NotEqual(Guid.Empty, sessionMaterial.Id);
            Assert.Equal(sessionId, sessionMaterial.SessionId);
            Assert.Equal(title, sessionMaterial.Title);
            Assert.Equal(description, sessionMaterial.Description);
            Assert.Equal(fileUrl, sessionMaterial.FileUrl);
            Assert.Equal(fileType, sessionMaterial.FileType);
            Assert.Equal(uploadedBy, sessionMaterial.UploadedBy);
            Assert.InRange(sessionMaterial.UploadedAt, beforeUploadTime, afterUploadTime);
            Assert.Null(sessionMaterial.UpdatedBy);
            Assert.Null(sessionMaterial.UpdatedAt);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_creation(string? description)
        {
            // Act
            SessionMaterial sessionMaterial = CreateSessionMaterial(description: description);

            // Assert
            Assert.Null(sessionMaterial.Description);
        }

        [InlineData("session material new description")]
        [InlineData(null)]
        [Theory]
        public void Session_material_must_be_updated_with_valid_inputs(string? newDescription)
        {
            // Arrange
            var sessionMaterial = CreateSessionMaterial();

            var id = sessionMaterial.Id;
            var sessionId = sessionMaterial.SessionId;
            var uploadedAt = sessionMaterial.UploadedAt;
            var uploadedBy = sessionMaterial.UploadedBy;

            var newTitle = "session material new title";
            var newFileUrl = "https://example.com/new-file.pdf";
            var newFileType = SessionMaterialFileType.Image;
            var updatedBy = Guid.NewGuid();

            var beforeUpdateTime = DateTimeOffset.UtcNow;

            // Act
            sessionMaterial.UpdateDetails(newTitle, newDescription, newFileUrl, newFileType, updatedBy);

            var afterUpdateTime = DateTimeOffset.UtcNow;

            // Assert
            Assert.Equal(id, sessionMaterial.Id);
            Assert.Equal(sessionId, sessionMaterial.SessionId);
            Assert.Equal(uploadedAt, sessionMaterial.UploadedAt);
            Assert.Equal(uploadedBy, sessionMaterial.UploadedBy);
            Assert.Equal(newTitle, sessionMaterial.Title);
            Assert.Equal(newDescription, sessionMaterial.Description);
            Assert.Equal(newFileUrl, sessionMaterial.FileUrl);
            Assert.Equal(newFileType, sessionMaterial.FileType);
            Assert.NotNull(sessionMaterial.UpdatedBy);
            Assert.Equal(updatedBy, sessionMaterial.UpdatedBy);
            Assert.NotNull(sessionMaterial.UpdatedAt);
            Assert.InRange(sessionMaterial.UpdatedAt ?? default, beforeUpdateTime, afterUpdateTime);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [Theory]
        public void Empty_description_must_be_saved_as_null_for_update(string? newDescription)
        {
            // Arrange
            var sessionMaterial = CreateSessionMaterial();

            var newTitle = "session material new title";
            var newFileUrl = "https://example.com/new-file.pdf";
            var newFileType = SessionMaterialFileType.Image;
            var updatedBy = Guid.NewGuid();

            // Act
            sessionMaterial.UpdateDetails(newTitle, newDescription, newFileUrl, newFileType, updatedBy);

            // Assert
            Assert.Null(sessionMaterial.Description);
        }

        [Fact]
        public void Title_must_be_trimmed_for_creation()
        {
            // Arrange
            var title = " session material title ";

            // Act
            SessionMaterial sessionMaterial = CreateSessionMaterial(title: title);

            // Assert
            Assert.Equal("session material title", sessionMaterial.Title);
        }

        [Fact]
        public void Description_must_be_trimmed_for_creation()
        {
            // Arrange
            var description = " session material description ";

            // Act
            SessionMaterial sessionMaterial = CreateSessionMaterial(description: description);

            // Assert
            Assert.Equal("session material description", sessionMaterial.Description);
        }

        [Fact]
        public void File_url_must_be_trimmed_for_creation()
        {
            // Arrange
            var fileUrl = " https://example.com/file.pdf ";

            // Act
            SessionMaterial sessionMaterial = CreateSessionMaterial(fileUrl: fileUrl);

            // Assert
            Assert.Equal("https://example.com/file.pdf", sessionMaterial.FileUrl);
        }

        [Fact]
        public void Title_must_be_trimmed_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var newTitle = " session material new title ";

            // Act
            sessionMaterial.UpdateDetails(newTitle, sessionMaterial.Description, sessionMaterial.FileUrl, sessionMaterial.FileType, Guid.NewGuid());

            // Assert
            Assert.Equal("session material new title", sessionMaterial.Title);
        }

        [Fact]
        public void Description_must_be_trimmed_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var newDescription = " session material new description ";

            // Act
            sessionMaterial.UpdateDetails(sessionMaterial.Title, newDescription, sessionMaterial.FileUrl, sessionMaterial.FileType, Guid.NewGuid());

            // Assert
            Assert.Equal("session material new description", sessionMaterial.Description);
        }

        [Fact]
        public void File_url_must_be_trimmed_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var newFileUrl = " https://example.com/new-file.pdf ";

            // Act
            sessionMaterial.UpdateDetails(sessionMaterial.Title, sessionMaterial.Description, newFileUrl, sessionMaterial.FileType, Guid.NewGuid());

            // Assert
            Assert.Equal("https://example.com/new-file.pdf", sessionMaterial.FileUrl);
        }

        [Fact]
        public void Session_id_is_required_for_creation()
        {

            // Arrange
            var sessionId = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(sessionId: sessionId));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.SessionIdIsRequired, domainError.Code);

        }

       
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_creation(string? title)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(title: title!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.TitleIsRequired, domainError.Code);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void Title_is_required_for_update(string? newTitle)
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var title = sessionMaterial.Title;
            
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => sessionMaterial.UpdateDetails(newTitle!, sessionMaterial.Description, sessionMaterial.FileUrl, sessionMaterial.FileType, Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.TitleIsRequired, domainError.Code);
            Assert.Equal(title, sessionMaterial.Title);
            Assert.Null(sessionMaterial.UpdatedAt);
        }

        [Fact]
        public void Title_length_should_not_exceed_200_characters_for_creation()
        {
            // Arrange
            var title = new string('a', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(title: title));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.TitleIsTooLong, domainError.Code);
        }

        [Fact]
        public void Title_length_should_not_exceed_200_characters_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var title = sessionMaterial.Title;
            
            var newTitle = new string('a', 201);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => sessionMaterial.UpdateDetails(newTitle, sessionMaterial.Description, sessionMaterial.FileUrl, sessionMaterial.FileType, Guid.NewGuid()));
            
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.TitleIsTooLong, domainError.Code);
            Assert.Equal(title, sessionMaterial.Title);
            Assert.Null(sessionMaterial.UpdatedAt);
        }

        [Fact]
        public void Description_length_should_not_exceed_5000_characters_for_creation()
        {
            // Arrange
            var description = new string('a', 5001);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(description: description));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.DescriptionIsTooLong, domainError.Code);
        }

        [Fact]
        public void Description_length_should_not_exceed_5000_characters_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();
            
            var description = sessionMaterial.Description;

            var newDescription = new string('a', 5001);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => sessionMaterial.UpdateDetails(sessionMaterial.Title, newDescription, sessionMaterial.FileUrl, sessionMaterial.FileType, Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.DescriptionIsTooLong, domainError.Code);
            Assert.Equal(description, sessionMaterial.Description);
            Assert.Null(sessionMaterial.UpdatedAt);
        }

        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void File_url_is_required_for_creation(string? fileUrl)
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(fileUrl: fileUrl!));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.FileUrlIsRequired, domainError.Code);
        }


        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [Theory]
        public void File_url_is_required_for_update(string? newFileUrl)
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var fileUrl = sessionMaterial.FileUrl;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => sessionMaterial.UpdateDetails(sessionMaterial.Title, sessionMaterial.Description, newFileUrl!, sessionMaterial.FileType, Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.FileUrlIsRequired, domainError.Code);
            Assert.Equal(fileUrl, sessionMaterial.FileUrl);
            Assert.Null(sessionMaterial.UpdatedAt);
        }

        [Fact]
        public void File_url_length_should_not_exceed_500_characters_for_creation()
        {
            // Arrange
            var fileUrl = new string('a', 501);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(fileUrl: fileUrl));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.FileUrlIsTooLong, domainError.Code);
        }

        [Fact]
        public void File_url_length_should_not_exceed_500_characters_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var fileUrl = sessionMaterial.FileUrl;

            var newFileUrl = new string('a', 501);

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => sessionMaterial.UpdateDetails(sessionMaterial.Title, sessionMaterial.Description, newFileUrl, sessionMaterial.FileType, Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.FileUrlIsTooLong, domainError.Code);
            Assert.Equal(fileUrl, sessionMaterial.FileUrl);
            Assert.Null(sessionMaterial.UpdatedAt);
        }

        [Fact]
        public void File_type_must_be_valid_for_creation()
        {
            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(fileType: (SessionMaterialFileType)999));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.FileTypeIsInvalid, domainError.Code);
        }

        [Fact]
        public void File_type_must_be_valid_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var fileType = sessionMaterial.FileType;

            var newFileType = (SessionMaterialFileType)999;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => sessionMaterial.UpdateDetails(sessionMaterial.Title, sessionMaterial.Description, sessionMaterial.FileUrl, newFileType, Guid.NewGuid()));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.FileTypeIsInvalid, domainError.Code);
            Assert.Equal(fileType, sessionMaterial.FileType);
            Assert.Null(sessionMaterial.UpdatedAt);
        }   

        [Fact]
        public void Uploaded_by_is_required_for_creation()
        {
            // Arrange
            var uploadedBy = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => CreateSessionMaterial(uploadedBy: uploadedBy));
            
            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.UploadedByIsRequired, domainError.Code);
        }

        [Fact]
        public void Updated_by_is_required_for_update()
        {
            // Arrange
            SessionMaterial sessionMaterial = CreateSessionMaterial();

            var newUpdatedBy = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<BusinessRuleException>(() => sessionMaterial.UpdateDetails(sessionMaterial.Title, sessionMaterial.Description, sessionMaterial.FileUrl, sessionMaterial.FileType, newUpdatedBy));

            DomainError domainError = Assert.Single(exception.Errors);
            Assert.Equal(DomainErrors.SessionMaterial.UpdatedByIsRequired, domainError.Code);
            Assert.Null(sessionMaterial.UpdatedBy);
            Assert.Null(sessionMaterial.UpdatedAt);
        }

        public static SessionMaterial CreateSessionMaterial(Guid? sessionId = null, string title = "session material title", string? description = "session material description", 
            string fileUrl = "https://example.com/file.pdf", SessionMaterialFileType fileType = SessionMaterialFileType.Pdf, Guid? uploadedBy = null)
        {
            return new(sessionId ?? Guid.NewGuid(), title, description, fileUrl, fileType, uploadedBy ?? Guid.NewGuid());
        }
    }
}
