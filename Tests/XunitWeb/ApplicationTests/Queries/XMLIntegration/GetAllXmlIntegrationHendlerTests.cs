//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetAllXmlIntegrationHendlerTests :BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetAllXmlIntegrationHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetAllXmlIntegration_ItemsListInitialized()
//        {
//            var query = new XmlIntegrationQueries.GetAllXmlIntegrationQuery();

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//        }
//    }
//}
