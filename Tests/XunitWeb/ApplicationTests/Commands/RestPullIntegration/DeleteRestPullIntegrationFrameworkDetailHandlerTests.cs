//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class DeleteRestPullIntegrationFrameworkDetailHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteRestPullIntegrationFrameworkDetailHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Detail_CanBeDeleted_WhenIdIsValid()
//        {            
//            int validDetailId = 3; // must exist in DB
//            var command = new DeleteRestPullIntegrationFrameworkDetailCommand(validDetailId);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result);
//        }


//        [Fact]
//        public async Task DetailConfiguration_ReturnFalse_WhenIdIsInvalid()
//        {
           
//            var command = new DeleteRestPullIntegrationFrameworkDetailCommand(0);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.False(result);
//        }

//        [Fact]
//        public async Task DetailConfiguration_CanClear_WhenSingleRecordExists()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            int singleRecordId = 6; // Only one record for HeaderID and DetailEntityId

//            var command = new DeleteRestPullIntegrationFrameworkDetailCommand(singleRecordId);

//            var result = await mediator.Send(command);

//            Assert.True(result);
//        }
//    }
//}