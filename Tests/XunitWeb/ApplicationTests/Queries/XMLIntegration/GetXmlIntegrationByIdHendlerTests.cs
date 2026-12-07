//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetXmlIntegrationByIdHendlerTests :BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetXmlIntegrationByIdHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetByIdAsync_ReturnsXmlIntegration_WhenExists()
//        {
//            // ID must exist (based on your seed data)
//            var query = new XmlIntegrationQueries.GetXmlIntegrationByIdQuery(4);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Equal(4, result.Id);
//        }
          
//        [Fact]
//        public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
//        {
//            var query = new XmlIntegrationQueries.GetXmlIntegrationByIdQuery(999999);

//            var result = await _mediator.Send(query);

//            Assert.Null(result);
//        }
//    }
//}
