//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetDetailTableXmlIntegrationHendlerTests :BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetDetailTableXmlIntegrationHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetDetailTable_XmlIntegration_ItemsListInitialized()
//        {
//            // ID must exist (based on your seed data)
//            int tableId = 1;

//            var query = new XmlIntegrationQueries.GetDetailTableQuery(tableId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//        }
//    }
//}
