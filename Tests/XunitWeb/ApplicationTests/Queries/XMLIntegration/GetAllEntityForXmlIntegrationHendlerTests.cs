
//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetAllEntityForXmlIntegrationHendlerTests:BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetAllEntityForXmlIntegrationHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetAllEntityForXmlIntegration_ItemsListInitialized()
//        {
//            var query = new XmlIntegrationQueries.GetEntityForIntegrationQuery();

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//        }
//    }
//}
