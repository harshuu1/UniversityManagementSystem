//using Application.Modules.XMLIntegration.Commands;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.XMLIntegration
//{
//    public class DeleteXMLIntegrationDetailByHeaderHendlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteXMLIntegrationDetailByHeaderHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task DeleteXMLIntegrationDetailByHeader_CanBeDeleted()
//        {
//            // Arrange
//            int headerId = 2;

//            var command = new XMLIntegrationCommands.DeleteDetailByHeaderConfigurationIDCommand(headerId);

//            var deletedCount = await _mediator.Send(command);

//            // Assert
//            Assert.True(deletedCount > 0);

//        }

//        [Fact]
//        public async Task DeleteDetailByHeaderConfiguration_ShouldReturnZero_WhenHeaderIdDoesNotExist()
//        {
//            // Arrange
//            int headerConfigurationId = -999;
//            var command = new XMLIntegrationCommands.DeleteDetailByHeaderConfigurationIDCommand(headerConfigurationId);

//            // Act
//            var deletedCount = await _mediator.Send(command);

//            // Assert
//            Assert.Equal(0, deletedCount);
//        }
//    }
//}