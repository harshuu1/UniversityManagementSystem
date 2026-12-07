//using DTOs.RestPullIntegration;
//using Entities.Enums;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class CreateRestPullIntegrationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public CreateRestPullIntegrationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Integration_CanBeCreated()
//        {
//            // Arrange
//            var model = new RestPullIntegrationHeaderDto
//            {
//                Name = "LiIntegration",
//                Description = "Test Description",
//                APIURL = "https://dummyjson.com/users",
//                ApiUrlverb = "GET",
//                ResponseMode = ResponseMode.ApiCall
//            };

//            var command = new CreateRestPullIntegrationCommand(model);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result > 0, "Integration creation failed.");
//        }

//        [Fact]
//        public async Task Integration_CannotBeCreated_WithDuplicateName()
//        {
//            // Attempt to create a duplicate integration
//            var duplicateIntegration = new RestPullIntegrationHeaderDto
//            {
//                Name = "LiIntegration", // Same name as the existing one
//                Description = "Test Description",
//                APIURL = "https://dummyjson.com/users",
//                ApiUrlverb = "GET",
//                ResponseMode = ResponseMode.ApiCall
//            };

//            var command = new CreateRestPullIntegrationCommand(duplicateIntegration);

//            // Act & Assert
//            var exception = await Assert.ThrowsAsync<ApplicationException>(async () =>
//            {
//                await _mediator.Send(command);
//            });

//            Assert.Contains("already exists.", exception.Message);
//        }

//        [Fact]
//        public async Task Integration_CannotBeCreated_WhenValidationFails()
//        {
//            // Arrange
//            var invalidModel = new RestPullIntegrationHeaderDto
//            {
//                Name = "Integrauyuyution", // Same name as the existing one
//                Description = "Test Description",
//                APIURL = "dummyjson.com/users",
//                ApiUrlverb = "GET",
//                ResponseMode = ResponseMode.ApiCall
//            };

//            var command = new CreateRestPullIntegrationCommand(invalidModel);

//            // Act & Assert
//            var exception = await Assert.ThrowsAsync<ApplicationException>(async () =>
//            {
//                await _mediator.Send(command);
//            });

//            Assert.Equal("Invalid API URL.", exception.Message);
//        }
//    }
//}