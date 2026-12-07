//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetAllDetailXmlIntegrationHendlerTests:BaseTest
//    {

//        private readonly IMediator _mediator;

//        public GetAllDetailXmlIntegrationHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetAllDetailXmlIntegration_ItemsListInitialized() 
//        {
//            var query = new XmlIntegrationQueries.GetDetailXmlIntegrationQuery();

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//        }
//    }
//}
