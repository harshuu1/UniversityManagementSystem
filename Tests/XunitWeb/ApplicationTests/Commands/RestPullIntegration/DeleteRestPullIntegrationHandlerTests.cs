//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class DeleteRestPullIntegrationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteRestPullIntegrationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task RestPullIntegration_CanBeDeleted()
//        {
//            var command = new DeleteRestPullIntegrationCommand(6);

//            var result = await _mediator.Send(command);

//            Assert.IsType<bool>(result);
//        }

//        [Fact]
//        public async Task RestPullIntegration_ReturnsFalse_WhenHeaderIDNotExist()
//        {
//            // Arrange
//            var command = new DeleteRestPullIntegrationCommand(99999); // non-existing but valid ID

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.False(result);
//        }

//        [Fact]
//        public async Task RestPullIntegration_ReturnsFalse_WhenIdIsZero()
//        {

//            var command = new DeleteRestPullIntegrationCommand(0);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.False(result);
//        }

//    }
//}