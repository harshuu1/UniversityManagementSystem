////using Application.Modules.XMLIntegration.Queries;
//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetDetailEntityXmlIntegrationById :BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetDetailEntityXmlIntegrationById()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetDetailEntityByIdAsync_ReturnsXmlIntegration_WhenExists()
//        {
//            // ID must exist (based on your seed data)
//            int headerId = 1;

//            var query = new XmlIntegrationQueries.GetdetailEntityByIdQuery(headerId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//        }

        
//    }
//}
