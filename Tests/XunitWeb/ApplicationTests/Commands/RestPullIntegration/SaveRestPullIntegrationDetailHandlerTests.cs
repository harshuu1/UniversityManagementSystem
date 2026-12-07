//using DTOs.RestPullIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class SaveRestPullIntegrationDetailHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public SaveRestPullIntegrationDetailHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task DetailConfiguration_CanBeSaved()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var detailDto = new RestPullIntegrationDetailDto
//            {
//                HeaderID = 4,                 // Must exist in test DB
//                Entity = 2,
//                DetailEntityId = new List<int>
//                {
//                    7,8                // Valid DetailEntityIds
//                },
//            };

//            var command = new SaveRestPullIntegrationDetailCommand(detailDto);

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

//            var detailDto = new RestPullIntegrationDetailDto
//            {
//                HeaderID = 1007,
//                DetailTableId = 7,
//                DetailEntityFieldId = 14,
//                ResponseField = "detailTableId",
//                DetailTableFieldDefaultValue = null
//            };

//            var command = new SaveRestPullIntegrationDetailCommand(detailDto);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.Equal(1, result);
//        }
//        [Fact]
//        public async Task SaveDetailConfiguration_ShouldThrow_WhenDetailIsNull()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var command = new SaveRestPullIntegrationDetailCommand(null!);

//            var ex = await Assert.ThrowsAsync<ArgumentNullException>(() =>
//                mediator.Send(command));

//            Assert.Contains("Detail data is required.", ex.Message);
//        }
//    }
//}