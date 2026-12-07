//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class DeleteRestPullIntegrationFrameworkDetailByHeaderIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteRestPullIntegrationFrameworkDetailByHeaderIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task DetailConfiguration_CanBeDeleted_ByHeaderId()
//        {
//            // Arrange
//            int headerId = 6;

//            var command = new DeleteRestPullIntegrationFrameworkDetailByHeaderIdCommand(headerId);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result);
//        }
      
//        [Fact]
//        public async Task DetailConfiguration_ReturnsFalse_WhenIdIsInvalid()
//        {
//            var command = new DeleteRequestParametersByHeaderIdCommand(0);

//            var result = await _mediator.Send(command);

//            Assert.False(result);
//        }

//        [Fact]
//        public async Task DetailConfiguration_ReturnsFalse_WhenHeaderIdDoesNotExist()
//        {
//            // Arrange
//            int headerId = 99999;

//            var command = new DeleteRestPullIntegrationFrameworkDetailByHeaderIdCommand(headerId);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.False(result);
//        }
//    }
//}