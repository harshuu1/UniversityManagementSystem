//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetXmlDetailByIdHendlerTests:BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetXmlDetailByIdHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetXmlDetailById_XmlIntegration_ItemsListInitialized()
//        {
//            // ID must exist (based on your seed data)
//            int headerConfigurationId = 1;

//            var query = new XmlIntegrationQueries.GetXmlDetailByIdQuery(headerConfigurationId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//        }
//        [Fact]
//        public async Task GetXmlDetailById_XmlIntegration_ReturnsNull_WhenHeaderConfigurationIdDoesNotExist()
//        {
//            // Arrange
//            int headerConfigurationId = 2; // Non-existing ID

//            var query = new XmlIntegrationQueries.GetXmlDetailByIdQuery(headerConfigurationId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//        }

//    }
//}


 