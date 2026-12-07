//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Entities.Models.Request;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetXmlIntegrationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetXmlIntegrationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetXmlIntegration_ItemsListInitializedByFiltere()
//        {
//            // Arrange
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10
//            };

//            var query = new XmlIntegrationQueries.GetXmlIntegrationQuery(request);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
            
//        }
//    }
//}
