//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetFieldsXmlIntregationByTableIdHendlerTests:BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetFieldsXmlIntregationByTableIdHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetFieldsByTableId_XmlIntegration_ItemsListInitialized()
//        {
//            // ID must exist (based on your seed data)
//            int tableId = 1;

//            var query = new XmlIntegrationQueries.GetFieldsByTableIdForIntegrationQuery(tableId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//        }
//        [Fact]
//        public async Task GetFieldsByTableId_XmlIntegration_ReturnsEmptyList_WhenTableIdDoesNotExist()
//        {
//            // Arrange
//            int tableId = -1; // Non-existing TableId

//            var query = new XmlIntegrationQueries.GetFieldsByTableIdForIntegrationQuery(tableId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }

//    }
//}
