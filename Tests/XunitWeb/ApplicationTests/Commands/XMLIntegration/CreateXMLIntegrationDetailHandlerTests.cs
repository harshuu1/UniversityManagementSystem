//using Application.Modules.XMLIntegration.Commands;
//using DTOs.XmlIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.XMLIntegration
//{
//    public class CreateXMLIntegrationDetailHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public CreateXMLIntegrationDetailHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task XMLIntegrationDetail_CanBeCreated()
//        {
//            // Arrange
//            var model = new XmlIntegrationDetailDTO
//            {
//                HeaderConfigurationID = 2,
//                FileFieldName = "TestField",
//                FieldDefinitionID = 2,
//                FieldDefinationName = "Test Definition",
//                EntityId = 3,
//                DetailEntity = 4,
//                DetailEntityName = "Detail Entity",
//                DetailFieldId = 5,
//                EntityName = "Main Entity",
//                DetailFieldName = "Detail Field"
//            };

//            var command = new XMLIntegrationCommands.CreateXmlIntegrationDetailCommand(model);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }
//    }
//}
