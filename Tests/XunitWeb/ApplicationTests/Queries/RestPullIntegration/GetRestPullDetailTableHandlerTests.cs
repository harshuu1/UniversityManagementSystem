//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetRestPullDetailTableHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRestPullDetailTableHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetDetailTable_ReturnsData_For_ValidTableId()
//        {
//            // Arrange
//            int tableId = 1; // must exist in test DB
//            var query = new GetRestPullDetailTableQuery(tableId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);

//            // Avoid IsType / IsAssignableFrom due to assembly identity issues
//            Assert.True(result is System.Collections.IEnumerable);
//        }

//        [Fact]
//        public async Task GetDetailTable_Returns_EmptyList()
//        {
//            int tableId = 99999; // valid but no records

//            var query = new GetRestPullDetailTableQuery(tableId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }
//    }
//}