//using Application.Modules.FileIntegration.Commands;
//using Entities.Models.FileIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration
//{
//    public class ValidateFileExistsCommandTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public ValidateFileExistsCommandTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnEmptyString_WhenFileExists()
//        {
//            // Arrange
//            var config = new FileIntegrationHeaderModel
//            {
//                Name = "XUNIT_VALIDATE_FILE_EXISTS",
//                FileName = "existing_test_file.csv",
//                NetworkFolder = "TestFiles" // folder configured in test environment
//            };

//            // Act
//            var result = await _mediator.Send(
//                new ValidateFileExistsCommand(config));

//            // Assert
//            Assert.IsType<string>(result);
//            Assert.Equal(string.Empty, result);
//        }
//        [Fact]
//        public async Task Handle_ShouldReturnErrorMessage_WhenFileDoesNotExist()
//        {
//            // Arrange
//            var config = new FileIntegrationHeaderModel
//            {
//                Name = "XUNIT_VALIDATE_FILE_MISSING",
//                FileName = "missing_file.csv",
//                NetworkFolder = "TestFiles"
//            };

//            // Act
//            var result = await _mediator.Send(
//                new ValidateFileExistsCommand(config));

//            // Assert
//            Assert.IsType<string>(result);
//            Assert.False(string.IsNullOrWhiteSpace(result));
//        }
//        [Fact]
//        public async Task Handle_ShouldReturnError_WhenFolderPathIsInvalid()
//        {
//            // Arrange
//            var config = new FileIntegrationHeaderModel
//            {
//                Name = "XUNIT_VALIDATE_INVALID_FOLDER",
//                FileName = "test.csv",
//                NetworkFolder = "Invalid/Path"
//            };

//            // Act
//            var result = await _mediator.Send(
//                new ValidateFileExistsCommand(config));

//            // Assert
//            Assert.IsType<string>(result);
//            Assert.False(string.IsNullOrWhiteSpace(result));
//        }
//    }
//}
