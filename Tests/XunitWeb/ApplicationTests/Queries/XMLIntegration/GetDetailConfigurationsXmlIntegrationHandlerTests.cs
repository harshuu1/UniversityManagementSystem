//using Application.Modules.XMLIntegration.Queries;
//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetDetailConfigurationsXmlIntegrationHandlerTests:BaseTest

//    {
//        private readonly IMediator _mediator;

//        public GetDetailConfigurationsXmlIntegrationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetDetailConfigurationsXmlIntegration_ItemsListInitializedByFiltere()
//        {
//            // Arrange
//            int headerId = 1;
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10
//            };

//            var query = new XmlIntegrationQueries.GetDetailConfigurationsXmlIntegrationQuery(request,headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);

//        }
//    }
//}
