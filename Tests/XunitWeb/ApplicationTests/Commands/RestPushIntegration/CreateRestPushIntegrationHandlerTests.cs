//using DTOs.RestPushIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//namespace XunitWeb.ApplicationTests.Commands.RestPushIntegration
//{

//    public class CreateRestPushIntegrationHandlerTests : BaseTest
//    {
//        [Fact]
//        public async Task Intigration_CanBeCreated()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                Name = "Integration Insert",
//                Description = "Test Description",
//                jsonFileName = "sdjhf.json",
//                AuthenticationType = Entities.Enums.AuthenticationType.NoAuth,
//                APIURL = "https://api.test.com/push",
//                APIKeyName = "x-api-key",
//                APIKeyValue = "testkey123",
//                ParameterType = 1,
//                BasicAuthUsername = "testuser",
//                BasicAuthPassword = "password123",
//                KeyNameOfPassword = "password",
//                KeyValueOfPassword = "password123",
//                Entity = 1,
//                TaskEnabled = false
//            };

//            var command = new CreateRestPushIntegrationCommand(model);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }

//    [Fact]
//        public async Task Intigration_CanBeDuplicate()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                Name = "Integration",
//                Description = "Test Description"
//            };

//            var command = new CreateRestPushIntegrationCommand(model);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }
//    }
//}

      