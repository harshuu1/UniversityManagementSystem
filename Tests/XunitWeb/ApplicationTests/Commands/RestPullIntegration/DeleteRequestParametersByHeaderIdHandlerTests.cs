//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class DeleteRequestParametersByHeaderIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteRequestParametersByHeaderIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task RequestParameters_CanBeDeleted_ById()
//        {

//            int Id = 9; // must exist in test DB

//            var command = new DeleteRequestParametersByHeaderIdCommand(Id);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result);
//        }

//        [Fact]
//        public async Task RequestParameters_ReturnsFalse_WhenIdIsInvalid()
//        {
//            var command = new DeleteRequestParametersByHeaderIdCommand(0);

//            var result = await _mediator.Send(command);

//            Assert.False(result);
//        }

//        [Fact]
//        public async Task DeleteRequestParameters_ReturnsFalse_WhenIdDoesNotExist()
//        {
//            int headerId = 99999; // valid but non-existing

//            var command = new DeleteRequestParameterCommand(headerId);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.False(result);
//        }
//    }
//}