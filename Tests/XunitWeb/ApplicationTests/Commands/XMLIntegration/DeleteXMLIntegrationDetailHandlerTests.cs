//using Application.Modules.XMLIntegration.Commands;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.XMLIntegration
//{
//    public class DeleteXMLIntegrationDetailHandlerTests:BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteXMLIntegrationDetailHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task DeleteDetailXMLIntegration_CanBeDeleted()
//        {
//            var command = new XMLIntegrationCommands.DeleteDetailXmlIntegrationCommand(18);

//            var result = await _mediator.Send(command);

//            Assert.IsType<string>(result);
//        }
//    }
//}
