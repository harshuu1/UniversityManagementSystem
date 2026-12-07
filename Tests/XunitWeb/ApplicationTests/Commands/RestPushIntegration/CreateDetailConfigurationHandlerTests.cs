//using DTOs.RestPushIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//namespace XunitWeb.ApplicationTests.Commands.RestPushIntegration
//{

//    public class CreateDetailConfigurationHandlerTests : BaseTest
//    {
//        [Fact]
//        public async Task DetailConfiguration_CanBeSaved()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var detailDto = new RestPushIntegrationDetailDTO
//            {
//                HeaderID = 2010,                 // Must exist in test DB
//                Entity = 1,               
//                DetailEntityCollection = new List<int>
//                {
//                    5,6                // Valid DetailEntityIds
//                },
//            };

//            var command = new SaveDetailConfigurationCommand(detailDto);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }

//        [Fact]
//        public async Task ControlMapping_CanBeSaved()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var detailDto = new RestPushIntegrationDetailDTO
//            {
//                HeaderID = 2010,
//                DetailEntityId = 5,
//                DetailFieldID = 8,
//                RequestParam = "parentName"        
//            };

//            var command = new SaveDetailConfigurationCommand(detailDto);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.Equal(1, result);
//        }

//        [Fact]
//        public async Task SaveDetailConfiguration_ShouldThrow_WhenDetailIsNull()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var command = new SaveDetailConfigurationCommand(null!);

//            // Act & Assert
//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                mediator.Send(command));

//            Assert.Equal("Integration data is required.", ex.Message);
//        } 
//    }
//}